using InventoryOfThings.Data.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Core.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        //Additional Queries for Products - just declaration
        bool ReturnProduct(Guid id);

        bool RentProduct(Guid id);
    }
}
