using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryOfThings.Pages
{
    public class ReturnModel : PageModel
    {
        IUnitOfWork uow;
        
        public void OnGet()
        {

        }

        public Product GetItemByGuid(string barcode)
        {
            /// Get object by QR - Code
            var product = uow.Products.FindOneAsync(b => b.QR == barcode).Result;
            /// Dispose
            uow.Dispose();

            return product;
        }
    }
}