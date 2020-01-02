using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using InventoryOfThings.BackgroundWorker;
using InventoryOfThings.Helper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using WebEssentials.AspNetCore.Pwa;

namespace InventoryOfThings.Installers
{
    public class MVCInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            // ******
            // BLAZOR COOKIE Auth Code (begin)
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            services.AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie();
            // BLAZOR COOKIE Auth Code (end)
            // ******

            services.AddRazorPages();
            services.AddServerSideBlazor().AddCircuitOptions(o =>
            {
                
                o.DetailedErrors = true;
                
            });
            //services.AddMvc(
            //    //This line is necessary or else we get an error if we want to access the swagger.json file
            //    //That is because the WebEssentials.PWA package is not fully compatible with Swashbuckle (nuget package for the swagger documentation)
            //    //It basically disables some pwa functionality in order for swagger to work
            //    //see more here: https://github.com/TrilonIO/aspnetcore-angular-universal/issues/656
            //    c =>
            //    {
            //        c.Conventions.Add(new ApiExplorerIgnores());
            //        c.EnableEndpointRouting = false;
            //    }

            //).SetCompatibilityVersion(CompatibilityVersion.Version_3_0);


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
            //services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new OpenApiInfo
            //    {
            //        Version = "v1",
            //        Title = "ToDo API",
            //    });
            //});

            //services.AddHostedService<Worker>();

            // ******
            // BLAZOR COOKIE Auth Code (begin)
            // From: https://github.com/aspnet/Blazor/issues/1554
            // HttpContextAccessor
            services.AddHttpContextAccessor();
            services.AddScoped<HttpContextAccessor>();
            services.AddHttpClient();
            services.AddScoped<HttpClient>();
            // BLAZOR COOKIE Auth Code (end)
            // ******
        }
    }
}
