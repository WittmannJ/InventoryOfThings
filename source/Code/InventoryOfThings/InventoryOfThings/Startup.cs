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
using SwaggerOptions = InventoryOfThings.Options.SwaggerOptions;
using Microsoft.Extensions.Hosting;
using EmbeddedBlazorContent;

// ******
// BLAZOR COOKIE Auth Code (begin)
using Microsoft.AspNetCore.Authentication.Cookies;

using System.Net.Http;
// BLAZOR COOKIE Auth Code (end)
// ******


namespace InventoryOfThings
{
    public class Startup
    {
        private readonly IConfiguration configuration;
        public Startup(IWebHostEnvironment env, IConfiguration configuration)
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);

            this.configuration = configuration;
        }


        public void ConfigureServices(IServiceCollection services)
        {
            services.InstallServicesInAssembly(configuration);

            
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            #if DEBUG
                try
                {
                //this line is necessary to enable the auto-refresh of the browser with the npm package 'browser-sync'. See this    Linkformoreinformation:https://weblog.west-wind.com/posts/2019/May/18/Live-Reloading-Server-Side-ASPNET-Core-Apps 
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

            //app.UseStaticFiles();

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            //var swaggerOptions = new SwaggerOptions();
            //configuration.GetSection(nameof(SwaggerOptions)).Bind(swaggerOptions);
            //app.UseSwagger(options =>
            //{
            //    options.RouteTemplate = swaggerOptions.JsonRoute;
            //});

            //app.UseSwaggerUI(options =>
            //{
            //    options.SwaggerEndpoint(swaggerOptions.UIEndpoint, swaggerOptions.Description);
            //});

            app.UseRouting();

            // ******
            // BLAZOR COOKIE Auth Code (begin)
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();
            app.UseAuthentication();
            //app.UseAuthorization();
            // BLAZOR COOKIE Auth Code (end)
            // ******

            app.UseEmbeddedBlazorContent(typeof(MatBlazor.BaseMatComponent).Assembly);

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                //endpoints.MapControllerRoute(
                //    name: "default",
                //    pattern: "{controller=Home}/{action=Index}/{id?}");
                //endpoints.MapRazorPages();
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
