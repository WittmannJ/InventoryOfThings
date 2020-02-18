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
        /// Changes the amount of the product (available, rent) based on the given amountToRent
        /// </summary>
        /// <param name="id"> identifier of the specific product. </param>
        /// <param name="amountToRent"> amount of the given products which should be rent. </param>
        /// <returns>   true => operation successful
        ///             false => operation failed (Product couldn`t be found, status mismatch) 
        /// </returns>
        public async Task<bool> RentProduct(Guid id, int amountToRent)
        {
            var product = await this.Context.Set<Product>().FindAsync(id);

            if(product == null)
            {
                return false;
            }
            
            if (product.AmountAvailable >= amountToRent)
            {
                product.AmountRent = product.AmountRent + amountToRent;
                product.AmountAvailable = product.AmountAvailable - amountToRent;

                if (product.AmountAvailable == 0)
                {
                    product.IsAvailable = false;
                }

                this.Context.Update(product);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Changes the amount of the product (available, rent) based on the given amountToRent
        /// </summary>
        /// <param name="id"> identifier of the specific product. </param>
        /// <param name="amountToReturn"> amount of the given products which should be returned. </param>
        /// <returns>   true => operation successful
        ///             false => operation failed (Product couldn`t be found, status mismatch) 
        /// </returns>
        public async Task<bool> ReturnProduct(Guid id, int amountToReturn)
        {
            var product = await this.Context.Set<Product>().FindAsync(id);

            if (product == null)
            {
                return false;
            }

            if (product.AmountRent >= amountToReturn)
            {
                product.AmountAvailable = product.AmountAvailable + amountToReturn;
                product.AmountRent = product.AmountRent - amountToReturn;

                if (product.AmountAvailable > 0)
                {
                    product.IsAvailable = true;
                }
                this.Context.Update(product);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Update product record in database
        /// </summary>
        /// <param name="productWithChanges">Object with the needed changes</param>
        public async void UpdateProduct (ProductEditDto productWithChanges)
        {
            // Get product from db
            Product product = await GetAsync(productWithChanges.Id);

            // Modify product
            product.Name = productWithChanges.Name;
            product.Description = productWithChanges.Description;
            product.ShortDescription = productWithChanges.ShortDescription;
            product.IsWorking = productWithChanges.IsWorking;
            product.IsAvailable = productWithChanges.IsAvailable;
            product.AmountAvailable = productWithChanges.AmountAvailable;
            product.AmountRent = productWithChanges.AmountRent;
            product.Picture = productWithChanges.Picture;
            product.LastCheckedOn = productWithChanges.LastCheckedOn;
            product.QR = productWithChanges.QR;

            // Update-Function 
            Context.Update(product);
        }
    }
}
