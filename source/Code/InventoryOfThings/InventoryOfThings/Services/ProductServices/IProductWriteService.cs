using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core.Domain;

namespace InventoryOfThings.Services.ProductServices
{
    public interface IProductWriteService
    {
        Task<bool> CreateProductAsync(ProductCreateDto productToCreate, Guid containerQR);
        Task<bool> AddProductToContainer(Guid productId, Guid containerId);
        Task<bool> UpdateProductAsync(ProductEditDto productToUpdate);
        Task<bool> DeleteProductAsync(Guid productId);
        Task<bool> ReturnProduct(Guid id, int amountToReturn);
        Task<bool> RentProduct(Guid id, int amountToRent);
        bool RemoveProductFromContainer(ref Container container, Guid productId);
    }
}
