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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="productQR"></param>
        /// <returns></returns>
        Task<bool> CheckIfQRCodeIsAlreadyAssignedToAProduct(Guid productQR);

        Task<bool> CheckIfQRCodeIsAlreadyAssignedToAContainer(Guid? productQR);

        // Check if the provided qr code for this product does not already belong to a container
        Task<bool> CheckIfQRCodeIsNotAlreadyAssignedToAContainer(Guid? productQR);

        Task<bool> CheckIfQRCodeIsAlreadyAssignedToAProduct(ProductDto productToCreate);

    }
}
