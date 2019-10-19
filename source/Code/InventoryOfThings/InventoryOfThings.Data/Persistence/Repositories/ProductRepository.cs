using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(InventoryOfThingsContext context) : base(context)
        {
        }

        public async Task<bool> CreateProduct(Product product)
        {
            await this.Context.AddAsync(product);
            var created = await this.Context.SaveChangesAsync();
            return created > 0;
        }

        /// <summary>
        /// Change the status of the given product.
        /// In this case we rent the product from the inventory (Product.IsAvailable = false) and thus is not available anymore.
        /// </summary>
        /// <param name="id"> identifier of the specific product. </param>
        /// <returns>   true => operation successful
        ///             false => operation failed (Product couldn`t be found, status mismatch) 
        /// </returns>
        public async Task<bool> RentProduct(Guid id)
        {
            var product = await this.Context.Set<Product>().FindAsync(id);

            if(product == null)
            {
                return false;
            }
            else if (product.IsAvailable)
            {
                product.IsAvailable = false;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Change the status of the given product.
        /// In this case we are returning the product back to the inventory (Product.IsAvailable = true) and thus its available again.
        /// </summary>
        /// <param name="id"> identifier of the specific product. </param>
        /// <returns>   true => operation successful
        ///             false => operation failed (Product couldn`t be found, status mismatch) 
        /// </returns>
        public async Task<bool> ReturnProduct(Guid id)
        {
            var product = await this.Context.Set<Product>().FindAsync(id);

            if (product == null)
            {
                return false;
            }
            else if (!product.IsAvailable)
            {
                product.IsAvailable = true;
                return true;
            }

            return false;
        }
    }
}
