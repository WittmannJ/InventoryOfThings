using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.BackgroundWorker;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Data.Persistence;
using InventoryOfThings.Data.Persistence.Repositories;
using InventoryOfThings.Services;
using InventoryOfThings.Services.ContainerServices;
using InventoryOfThings.Services.ProductServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Blazor.Fluxor;


namespace InventoryOfThings.Installers
{
    public class DbInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            //services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("InMemoryDb"));

            services.AddEntityFrameworkSqlite()
            .AddDbContext<InventoryOfThingsContext>();

            

            // Injected needed classes
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IContainerRepository, ContainerRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<InventoryOfThingsContext, InventoryOfThingsContext>();
            //services.AddScoped<IProductService, ProductService>();

            services.AddScoped<IProductReadService, ProductReadService>();
            services.AddScoped<IProductWriteService, ProductWriteService>();


            services.AddScoped<IContainerWriteService, ContainerWriteService>();
            services.AddScoped<IContainerReadService, ContainerReadService>();
            services.AddSingleton<IRfidReaderService, RfidReaderService>();
            services.AddFluxor(options => options
                .UseDependencyInjection(typeof(Startup).Assembly)
            );

            services.AddHostedService<ConsumeScopedServiceHostedService>();
            services.AddScoped<IScopedRfidProcessingService, ScopedRfidProcessingService>();
            

            
        }
    }
}
