using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryOfThings.Helper
{
    /**
     * This helper-class is needed for the swagger documentation to work
     * please do not modify this class as I [=Jakob] am not really sure what it does :/
     * I just know it is necessary to resolve some conflicts between the nuget packes Swashbuckle and WebEssentials.PWA
     */

    public class ApiExplorerIgnores : IActionModelConvention
    {
        public void Apply(ActionModel action)
        {
            if (action.Controller.ControllerName.Equals("Pwa"))
                action.ApiExplorer.IsVisible = false;
        }
    }
}
