using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Data.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebEssentials.AspNetCore.Pwa;
using Microsoft.Data.Sqlite;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Data.Persistence.Repositories;

namespace InventoryOfThings
{
    public class Startup
    {
        // TODO: Delete if unecessary - test before
        //OLD
        //public Startup(IConfiguration configuration)
        //{
        //    Configuration = configuration;
        //}
        //public IConfiguration Configuration { get; }

        public Startup(IHostingEnvironment env)
        {
            // Set up configuration sources.
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);


            using (var db = new InventoryOfThingsContext())
            {
                db.Database.EnsureCreated();
                db.Database.Migrate();
            }

        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            //// TODO: Checken, ob das erforderlich ist, der Context wird bereits im UoW definiert und weiter an die Reposweitergereicht
            //// Add DbContext and Sqlite connectionstring
            //services.AddDbContextPool<InventoryOfThingsContext>(options =>
            //{
            //    options.UseSqlite(new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = "InventoryOfThings.db" }.ToString()));
            //});

            // TODO: Maybe inject more classes
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IComponentRepository, ComponentRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<InventoryOfThingsContext, InventoryOfThingsContext>();

            // TODO: Inject needed classes (e.g. services.AddScoped<IRestaurantData, SqlRestaurantData>();)

            // TODO: Delete if unecessary - test before
            // Add framework services.
            //services.AddMvc();
            //services.AddEntityFrameworkSqlite()
            //.AddDbContext<InventoryOfThingsContext>();

            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddProgressiveWebApp(new PwaOptions
            {
                Strategy = ServiceWorkerStrategy.Minimal,
                RegisterServiceWorker = false,
                RegisterWebmanifest = false
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();
            app.UseMvc();
        }
    }
}
