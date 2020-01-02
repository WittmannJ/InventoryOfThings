using InventoryOfThings.BackgroundWorker;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Data.Persistence;
using InventoryOfThings.Data.Persistence.Repositories;
using InventoryOfThings.Services;
using InventoryOfThings.Services.ContainerServices;
using InventoryOfThings.Services.ProductServices;
using InventoryOfThings.Services.TransactionService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Blazor.Fluxor;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;

namespace InventoryOfThings.Installers
{
    public class DbInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            //services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("InMemoryDb"));

            services.AddEntityFrameworkSqlite()
            .AddDbContext<InventoryOfThingsContext>();

            //identity -> this is all needed for user management
            services.AddDefaultIdentity<IdentityUser>().AddEntityFrameworkStores<InventoryOfThingsContext>();
            //services.AddScoped<AuthenticationStateProvider, ServerAuthenticationStateProvider>();


            // Injected needed classes
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IContainerRepository, ContainerRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<InventoryOfThingsContext, InventoryOfThingsContext>();

            // Services for Products
            services.AddScoped<IProductReadService, ProductReadService>();
            services.AddScoped<IProductWriteService, ProductWriteService>();

            // Services for Containers
            services.AddScoped<IContainerWriteService, ContainerWriteService>();
            services.AddScoped<IContainerReadService, ContainerReadService>();

            // Services for Transactions
            services.AddScoped<ITransactionWriteService, TransactionWriteService>();
            services.AddScoped<ITransactionReadService, TransactionReadService>();

            // Services for Rfid Reader
            services.AddSingleton<IRfidReaderService, RfidReaderService>();
            services.AddFluxor(options => options
                .UseDependencyInjection(typeof(Startup).Assembly)
            );

            services.AddHostedService<ConsumeScopedServiceHostedService>();
            services.AddScoped<IScopedRfidProcessingService, ScopedRfidProcessingService>();
        }
    }
}
