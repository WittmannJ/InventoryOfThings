using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryOfThings.Pages
{
    public class RentModel : Microsoft.AspNetCore.Mvc.RazorPages.PageModel
    {
        
        private readonly IUnitOfWork _uow;
        public Product Product { get; set; }

        public RentModel(IUnitOfWork unitOfWork)
        {
            this._uow = unitOfWork;
        }
        public async Task<IActionResult> OnGet(Guid productId)
        {
            Product = await _uow.Products.GetAsync(productId);

            if(Product == null)
            {
                return RedirectToPage("./Error");
            }

            return Page();
        }
    }
}