using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GridShared;
using GridShared.Utility;
using Microsoft.Extensions.Primitives;

namespace InventoryOfThings.Services.ProductServices
{
    public interface IProductReadService
    {
        Task<List<ProductDto>> GetProductsAsync();

        Task<ProductDto> GetProductByIdAsync(Guid productId);

        Task<ProductEditDto> GetEditProductByIdAsync(Guid productId);

        Task<int> GetCountOfProducts();        

        Task<ProductDto> GetProductByQRAsync(Guid qrCode);

        Task<ContainerDto> GetContainerByProductId(Guid productId);

        /// <summary>
        /// Checks if the Guid is already being used as a QR-code for a product
        /// </summary>
        /// <param name="productQR"></param>
        /// <returns>true if the Guid is already being used or returns false if that is not the case</returns>
        Task<bool> CheckIfQRCodeIsAlreadyAssignedToAProduct(Guid productQR);

        /// <summary>
        /// returns true if the provided GUID is already being used, otherwise it returns false which means this Guid can be used. 
        /// </summary>
        /// <param name="productQR"></param>
        /// <returns>true if the Guid is already being used or returns false if that is not the case</returns>
        Task<bool> CheckIfQRCodeIsAlreadyAssignedToAContainer(Guid? productQR);
        
        /// <summary>
        /// Check if the provided qr code for this product does not already belong to a container
        /// </summary>
        /// <param name="productQR"></param>
        /// <returns>true if the Guids is NOT already being used or returns false if the Guid is not available anymore</returns>
        Task<bool> CheckIfQRCodeIsNotAlreadyAssignedToAContainer(Guid? productQR);

        Task<bool> CheckIfQRCodeIsAlreadyAssignedToAProduct(ProductDto productToCreate);

        Task<bool> CheckIfQRCodeIsAlreadyAssignedToAProduct(ProductCreateDto productToCreate);

        Task<string> GetLocationOfProduct(Guid productId);

        Task<ItemsDTO<ProductDto>> GetProductsGridRowsAsync(Action<IGridColumnCollection<ProductDto>> columns,
            QueryDictionary<StringValues> query);
    }
}
