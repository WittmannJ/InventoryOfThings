using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetProductsAsync();

        Task<bool> CreateProductAsync();

        Task<ProductDto> GetProductByIdAsync(ProductDto productId);

        Task<bool> UpdateProductAsync(ProductDto productToUpdate);

        Task<bool> DeleteProductAsync(ProductDto productId);

        Task<int> GetCountOfProducts();
        
    }
}
