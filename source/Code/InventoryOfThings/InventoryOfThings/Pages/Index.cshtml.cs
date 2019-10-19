using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Persistence;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryOfThings.Pages
{
    public class IndexModel : PageModel
    {
        IUnitOfWork uow; 

        public void OnGet()
        {
            /// Show-case for adding a object to database
            /// Create object
            //var p = new Product()
            //{
            //    Id = Guid.NewGuid(),
            //    Amount = 1,
            //    Description = "Testeintrag für einen Raspberry Pi 4",
            //    IsAvailable = true,
            //    IsWorking = true,
            //    Name = "RaspberryPi",
            //    Parent = null,
            //    ShortDescription = "short description",
            //    QR = "123456"
            //};
            ///// Add to context
            //uow.Products.Add(p);
            ///// Confirm
            //uow.Complete();
            ///// Dispose
            //uow.Dispose();


            /// Get object by QR - Code
            //var test = uow.Products.FindOne(b => b.QR == "123456");
            /// Dispose
            //uow.Dispose();

        }

        public IndexModel(IUnitOfWork unitOfWork)
        {
            uow = unitOfWork;
        }

    }
}
