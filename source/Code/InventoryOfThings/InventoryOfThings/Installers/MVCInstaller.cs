using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore.Swagger;
using WebEssentials.AspNetCore.Pwa;

namespace InventoryOfThings.Installers
{
    public class MVCInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddMvc(
                //This line is necessary or else we get an error if we want to access the swagger.json file
                //That is because the WebEssentials.PWA package is not fully compatible with Swashbuckle (nuget package for the swagger documentation)
                //It basically disables some pwa functionality in order for swagger to work
                //see more here: https://github.com/TrilonIO/aspnetcore-angular-universal/issues/656
                c => c.Conventions.Add(new ApiExplorerIgnores())
            ).SetCompatibilityVersion(CompatibilityVersion.Version_2_2);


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
    }
}
