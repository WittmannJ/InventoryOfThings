using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services.ProductServices
{
    public interface IProductReadService
    {
        Task<List<ProductDto>> GetProductsAsync();

        Task<ProductDto> GetProductByIdAsync(Guid productId);

        Task<int> GetCountOfProducts();        

        Task<ProductDto> GetProductByQRAsync(Guid qrCode);

        Task<ContainerDto> GetContainerByProductId(Guid productId);
    }
}
