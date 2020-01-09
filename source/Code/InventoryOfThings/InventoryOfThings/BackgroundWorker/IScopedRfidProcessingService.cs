using InventoryOfThings.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Ports;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace InventoryOfThings.BackgroundWorker
{
    internal interface IScopedRfidProcessingService
    {
        Task DoWork(CancellationToken stoppingToken);
    }

    internal class ScopedRfidProcessingService : IScopedRfidProcessingService
    {
        private int executionCount = 0;
        private List<uint> listOfReadRfidTagIds = new List<uint>();
        private readonly ILogger _logger;
        private readonly IRfidReaderService rfidReaderService;
        private readonly IConfiguration _configuration;
        private readonly SerialPort port = new SerialPort();        

        public ScopedRfidProcessingService(ILogger<ScopedRfidProcessingService> logger, 
                                           IRfidReaderService rfidReaderService,
                                           IConfiguration configuration)
        {
            _logger = logger;
            this.rfidReaderService = rfidReaderService;
            this._configuration = configuration;
            port.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);
        }

        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            var bufferSize = port.BytesToRead;
            if (bufferSize >= 4)
            {
                if (!this.port.IsOpen) return;
                string line = string.Empty;
                try
                {
                    line = port.ReadLine();
                    //port.DiscardInBuffer();
                    line = line.Trim();
                    if (line.Equals("\r") || string.IsNullOrEmpty(line))
                    {
                        return;
                    }
                    // remove special characters from string
                    line = line.Replace("\r\n", "").Replace("\r", "").Replace("\n", "").Replace("?", "").Replace("H","").Replace("(","");

                    //Add quality check, if line cannot be parsed into an uint then something is wrong
                    uint rfidTagIdInInt = uint.Parse(line);
                    listOfReadRfidTagIds.Add(rfidTagIdInInt);
                    if(listOfReadRfidTagIds.Count >= 1)
                    {
                        //Console.WriteLine(listOfReadRfidTagIds.ToString());
                        
                        uint biggestUint = 0;
                        foreach(uint rfidTagIdToCheck in listOfReadRfidTagIds){
                            if(rfidTagIdToCheck > biggestUint)
                            {
                                biggestUint = rfidTagIdToCheck;
                            }
                        }
                        this.rfidReaderService.SaveRfidId("" + biggestUint);
                        _logger.LogInformation($"Saved the RfidId: {biggestUint} in the rfidReaderService");
                        listOfReadRfidTagIds = new List<uint>();
                        port.DiscardInBuffer();
                    }

                    
                }
                catch (IOException ex)
                {
                    //process any errors
                    _logger.LogError(ex.StackTrace);
                }      
                catch (FormatException fe)
                {
                    _logger.LogError(fe.StackTrace);
                }
                catch (OverflowException oe)
                {
                    _logger.LogError(oe.StackTrace);
                }
            }
        }

        public async Task DoWork(CancellationToken stoppingToken)
        {
            try
            {
                port.PortName = _configuration["Rfid:Port"];
                port.BaudRate = int.Parse(_configuration["Rfid:Baudrate"]);
                // These values are set according to the default usage of Serial.begin() of the arduino framework
                // Therefore they mustn't be changed
                // More information: https://www.arduino.cc/reference/en/language/functions/communication/serial/begin/
                port.Parity = Parity.None;
                port.DataBits = 8;
                port.StopBits = StopBits.One;
                port.Open();
                _logger.LogInformation("[Rfid] Rfid-Reader is listening!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Background service is running!");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }

    public class ConsumeScopedServiceHostedService : BackgroundService
    {
        private readonly ILogger<ConsumeScopedServiceHostedService> _logger;
        

        public ConsumeScopedServiceHostedService(IServiceProvider services, ILogger<ConsumeScopedServiceHostedService> logger)
        {
            Services = services;
            _logger = logger;
        }

        public IServiceProvider Services { get;  }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Consume Scoped Service Hosted Service running.");

            await DoWork(stoppingToken);
        }

        private async Task DoWork(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Consume Scoped Service Hosted Service is working.");

            using (var scope = Services.CreateScope())
            {
                var scopedRfidProcessingService = scope.ServiceProvider.GetRequiredService<IScopedRfidProcessingService>();

                await scopedRfidProcessingService.DoWork(stoppingToken);
            }
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Consume Scoped Service Hosted Sevice is topping.");


            await Task.CompletedTask;
        }


    }

    
}
