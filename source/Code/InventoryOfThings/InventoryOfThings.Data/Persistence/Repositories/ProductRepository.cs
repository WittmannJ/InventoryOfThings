using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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

        public async Task<bool> CheckExistanceByQR(Guid? QR)
        {
            return await this.Context.Products.AnyAsync(o => o.QR.Equals(QR));
        }

        /// <summary>
        /// Create a new product in the database
        /// </summary>
        /// <param name="product">product which should be created in the database</param>
        /// <returns></returns>
        //public async Task<bool> CreateProduct(Product product)
        //{
        //    await this.Context.AddAsync(product);
        //    var created = await this.Context.SaveChangesAsync();
        //    return created > 0;
        //}
        public void CreateProduct(Product product)
        {
            this.Context.AddAsync(product);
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
                //TODO: Testen, ob das funktioniert - eventuell auch mit EDIT möglich
                this.Context.Update(product);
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
                this.Context.Update(product);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Update product record in database
        /// </summary>
        /// <param name="productWithChanges">Object with the needed changes</param>
        public async void UpdateProduct (ProductDto productWithChanges)
        {
            // Get product from db
            Product product = await GetAsync(productWithChanges.Id);

            // Modify product
            product.Name = productWithChanges.Name;
            product.Description = productWithChanges.Description;
            product.ShortDescription = productWithChanges.ShortDescription;
            product.IsWorking = productWithChanges.IsWorking;
            product.IsAvailable = productWithChanges.IsAvailable;
            product.Amount = productWithChanges.Amount;
            product.Picture = productWithChanges.Picture;
            product.QR = productWithChanges.QR;

            // Update-Function 
            Context.Update(product);
        }
    }
}
