using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InventoryOfThings.Pages
{
    public class InventoryModel : PageModel
    {
        private readonly InventoryOfThingsContext _context;

        public InventoryModel(InventoryOfThingsContext context)
        {
            _context = context;
        }

        public IList<Product> Products { get; set; }
        

        public async Task OnGetAsync()
        {
            Products = await _context.Products.ToListAsync();
        }
    }
}