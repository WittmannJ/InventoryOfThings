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

namespace InventoryOfThings.BackgroundWorker
{
    internal interface IScopedRfidProcessingService
    {
        Task DoWork(CancellationToken stoppingToken);
    }

    internal class ScopedRfidProcessingService : IScopedRfidProcessingService
    {
        private int executionCount = 0;
        private readonly ILogger _logger;
        private readonly IRfidReaderService rfidReaderService;
        private readonly SerialPort port = new SerialPort("COM1", 9600, Parity.None, 8, StopBits.Two);
        //private readonly SerialPort port = new SerialPort("/dev/ttyACM0", 9600);
        

        public ScopedRfidProcessingService(ILogger<ScopedRfidProcessingService> logger, IRfidReaderService rfidReaderService)
        {
            _logger = logger;
            this.rfidReaderService = rfidReaderService;
            //port.ReadBufferSize = 4;
            port.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);
            //port.DtrEnable = true;
            //port.RtsEnable = true;
            //port.Handshake = Handshake.None;

        }

        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //byte[] rfidIdInBytesBuffer = new byte[4];
            //var numberOfBytesRead = port.Read(rfidIdInBytesBuffer,0,4);
            var bufferSize = port.BytesToRead;
            if (bufferSize >= 4)
            {
                if (!this.port.IsOpen) return;
                //byte[] data = new byte[bufferSize];
                //port.Read(data, 0, bufferSize);
                string line = string.Empty;
                try
                {
                    line = port.ReadLine();
                    port.DiscardInBuffer();
                    line = line.Trim();
                    if (line.Equals("\r"))
                    {
                        return;
                    }

                    this.rfidReaderService.SaveRfidId("" + line);
                    _logger.LogInformation($"Saved the RfidId: {line} in the rfidReaderService");

                    //process your data if it is "DATA C", otherwise ignore
                }
                catch (IOException ex)
                {
                    //process any errors
                    _logger.LogError(ex.StackTrace);
                }

                //var data = port.ReadLine();

                
                //UInt32 result = BitConverter.ToUInt32(data, 0);
                


            }
            //if(numberOfBytesRead < 4 || numberOfBytesRead > 4)
            //{
            //    //we expect 4 bytes since a rfid-card's id consists of exactly that amount, so if we do not get 4 Bytes, then something went wrong!
            //    return;
            //}
            //var rfidId = BitConverter.ToUInt32(rfidIdInBytesBuffer,0);
            //port.DiscardInBuffer();
            //_logger.LogInformation($"Saved the RfidId: {rfidId} in the rfidReaderService");
            //_logger.LogInformation($"This Id: [{this.rfidReaderService.getLastScannedRfidId()}] was saved in the rfidReaderService");
            //this.rfidReaderService.SaveRfidId(""+rfidId);
        }

        public async Task DoWork(CancellationToken stoppingToken)
        {
            try
            {
                port.Open();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            while (!stoppingToken.IsCancellationRequested)
            {
                executionCount = (executionCount + 1) % 1000;

                _logger.LogInformation(
                    "Scoped Processing Service is working. Count: {Count}", executionCount);
                //this.rfidReaderService.SaveRfidId($"Demo Id from ScopedRfidProcessingService: {executionCount}");

                //var testoutput = await rfidReaderService.getFirstProduct();
                //_logger.LogInformation($"Product-Id: {testoutput.Id}");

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
