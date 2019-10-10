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
using Swashbuckle.AspNetCore.Swagger;
using InventoryOfThings.Helper;
using System.IO;

namespace InventoryOfThings
{
    public class Startup
    {
        public Startup(IHostingEnvironment env)
        {
            // Set up configuration sources.
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);


            // using (var db = new InventoryOfThingsContext())
            // {
            //    db.Database.EnsureCreated();
            //    db.Database.Migrate();
            // }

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

            // Injected needed classes
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IComponentRepository, ComponentRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<InventoryOfThingsContext, InventoryOfThingsContext>();

            // Add framework services. -  already done in InventoryOfThingsContext
            //services.AddMvc();
            services.AddEntityFrameworkSqlite()
            .AddDbContext<InventoryOfThingsContext>();

            
            services.AddMvc(
                //This line is necessary or else we get an error if we want to access the swagger.json file
                //That is because the WebEssentials.PWA package is not fully compatible with Swashbuckle (nuget package for the swagger documentation)
                //It basically disables some pwa functionality in order for swagger to work
                //see more here: https://github.com/TrilonIO/aspnetcore-angular-universal/issues/656
                c => c.Conventions.Add(new ApiExplorerIgnores())
            ).SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            

            services.AddProgressiveWebApp(new PwaOptions
            {
                Strategy = ServiceWorkerStrategy.Minimal,
                RegisterServiceWorker = false,
                RegisterWebmanifest = false
            });

            /** Swagger API-documentation
             * see documentation for swagger and .net here: https://docs.microsoft.com/de-de/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-2.2&tabs=visual-studio
             * This adds the self-generating Swagger documentation to the project
             * just call /swagger and you get an index.html file describing all available api's and also let's you test them without
             * the need for postman, curl, etc.
             */
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Info
                {
                    Version = "v1",
                    Title = "ToDo API",
                    Description = "A simple example ASP.NET Core Web API",
                    TermsOfService = "None",
                    Contact = new Contact
                    {
                        Name = "Shayne Boyer",
                        Email = string.Empty,
                        Url = "https://twitter.com/spboyer"
                    },
                    License = new License
                    {
                        Name = "Use under LICX",
                        Url = "https://example.com/license"
                    }
                });
            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            #if DEBUG
                try
                {
                    File.WriteAllText("browsersync-update.txt", DateTime.Now.ToString());
                }
                catch { 
                    // ignore
                }
            #endif
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
                app.UseHttpsRedirection();
            }

            app.UseStaticFiles();
            //app.UseCookiePolicy();

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                //Here we configure the path under which the swagger.json file can be found if the application is running.
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });

            app.UseMvc();
        }
    }
}
