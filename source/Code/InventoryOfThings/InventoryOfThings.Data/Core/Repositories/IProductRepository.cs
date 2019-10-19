using InventoryOfThings.Data.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Core.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        //Additional Queries for Products - just declaration
        Task<bool> ReturnProduct(Guid id);

        Task<bool> RentProduct(Guid id);
    }
}
