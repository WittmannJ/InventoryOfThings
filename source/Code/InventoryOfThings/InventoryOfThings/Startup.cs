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
using InventoryOfThings.Installers;

namespace InventoryOfThings
{
    public class Startup
    {
        public IConfiguration Configuration { get;  }
        public Startup(IHostingEnvironment env, IConfiguration configuration)
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);

            Configuration = configuration;
        }


        public void ConfigureServices(IServiceCollection services)
        {
            services.InstallServicesInAssembly(Configuration);         
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            #if DEBUG
                try
                {
                //this line is necessary to enable the auto-refresh of the browser with the npm package 'browser-sync'. See this Link for more information: https://weblog.west-wind.com/posts/2019/May/18/Live-Reloading-Server-Side-ASPNET-Core-Apps 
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
