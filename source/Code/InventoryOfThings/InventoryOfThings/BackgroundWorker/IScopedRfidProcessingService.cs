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

        public ScopedRfidProcessingService(ILogger<ScopedRfidProcessingService> logger, IRfidReaderService rfidReaderService)
        {
            _logger = logger;
            this.rfidReaderService = rfidReaderService;
        }

        public async Task DoWork(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                executionCount = (executionCount + 1) % 1000;

                _logger.LogInformation(
                    "Scoped Processing Service is working. Count: {Count}", executionCount);

                var testoutput = await rfidReaderService.getFirstProduct();
                _logger.LogInformation($"Product-Id: {testoutput.Id}");

                await Task.Delay(10000, stoppingToken);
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
