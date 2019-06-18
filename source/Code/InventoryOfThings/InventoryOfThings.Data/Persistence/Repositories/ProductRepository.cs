using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(InventoryOfThingsContext context) : base(context)
        {
        }

    }
}
