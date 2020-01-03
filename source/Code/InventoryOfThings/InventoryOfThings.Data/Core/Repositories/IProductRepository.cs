using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Shared;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Core.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        //Additional Queries for Products - just declaration
        Task<bool> ReturnProduct(Guid id, int amountToReturn);

        Task<bool> RentProduct(Guid id, int amountToRent);

        void CreateProduct(Product product);

        void UpdateProduct(ProductEditDto productWithChanges);

        Task<bool> CheckExistanceByQR(Guid? QR);
    }
}
