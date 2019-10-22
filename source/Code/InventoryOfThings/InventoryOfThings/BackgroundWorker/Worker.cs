using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InventoryOfThings.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace InventoryOfThings.BackgroundWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IRfidReaderService _rfidReaderService;
        private readonly SerialPort port = new SerialPort("COM5", 9600, Parity.None, 8, StopBits.Two);
        


        public Worker(ILogger<Worker> logger, IRfidReaderService rfidReaderService)
        {
            _logger = logger;
            _rfidReaderService = rfidReaderService;
        }

        private async void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //"1523286142\r\n1523286142\r\n"
            // Write the incoming data
            //var data = port.ReadExisting();
            //var data2 = data.Split("\r");
            //var test = Int32.Parse(data2[0]);
            //_logger.LogInformation(data);
            //await _context.rfidCards.AddAsync(new AppDbContext.RfidCard(port.ReadExisting()));
            //var success = rfidReaderService.AddId(port.ReadExisting());
            Console.WriteLine(port.ReadExisting());
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                // Start to listen
                port.Open();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                await Task.Delay(2500, stoppingToken);

                port.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);

                // Can crash if the port is already used, haven't found a way to detect it...
                

                // Just avoid console to return
               // Console.ReadKey();


            }
        }


    }
}
