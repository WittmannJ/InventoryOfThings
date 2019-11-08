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

        Task<bool> CreateProductAsync(ProductDto productToCreate, Guid containerQR);

        Task<bool> AddProductToContainer(Guid productId, Guid containerId);

        Task<ProductDto> GetProductByIdAsync(Guid productId);

        Task<bool> UpdateProductAsync(ProductDto productToUpdate);

        Task<bool> DeleteProductAsync(Guid productId);

        Task<int> GetCountOfProducts();

        Task<bool> ReturnProduct(Guid id);

        Task<bool> RentProduct(Guid id);

        Task<ProductDto> GetProductByQRAsync(Guid qrCode);

        Task<ContainerDto> GetContainerByProductId(Guid productId);



    }
}
