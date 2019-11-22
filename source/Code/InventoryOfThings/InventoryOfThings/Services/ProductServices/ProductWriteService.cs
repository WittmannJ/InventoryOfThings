using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;

namespace InventoryOfThings.Services.ProductServices
{
    public class ProductWriteService : GenericProductService, IProductWriteService
    {
        public readonly IProductReadService _productReadService;

        public ProductWriteService(IUnitOfWork uow, IContainerRepository containerRepository, IProductRepository productRepository, IProductReadService productReadService) : base(uow, containerRepository, productRepository)
        {
            this._productReadService = productReadService;
        }

        public async Task<bool> AddProductToContainer(Guid productId, Guid containerQR)
        {
            if (productId == null || containerQR == null)
            {
                return false;
            }

            var product = await _productRepository.FindOneAsync(product => product.Id.Equals(productId));
            if (product == null)
            {
                return false;
            }

            var container = await _containerRepository.FindOneAsync(container => container.QR.Equals(containerQR));
            if (container == null)
            {
                return false;
            }

            var oldContainerDto = await _productReadService.GetContainerByProductId(productId);
            if (oldContainerDto == null)
            {
                return false;
            }

            //Todo: Delete old Association

            var oldContainer = await _containerRepository.GetContainerById(oldContainerDto.Id);
            var oldContainerProductAssociation = oldContainer.Products.FirstOrDefault(b => b.ProductId.Equals(productId));

            var test = oldContainer.Products.Remove(oldContainerProductAssociation);

            var containerProduct = new ContainerProduct
            {
                ProductId = productId,
                ContainerId = container.Id
            };

            container.Products.Add(containerProduct);

            var success = await _unitOfWork.CompleteAsync();

            return success > 0;
        }

        public async Task<bool> CreateProductAsync(ProductDto productToCreate, Guid containerQR)
        {
            if (productToCreate == null)
            {
                throw new ArgumentNullException("The Product must contain a value");
            }

            if (containerQR.Equals(Guid.Empty))
            {
                throw new ArgumentException("The Guid cannot be Empty!");
            }
            
            // Check if the provided qr code for this product's container is not (in fact) assigned to another product as its qr code
            if (await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(containerQR))
            {
                throw new ArgumentException("You supplied a QR-code for the container that already belongs to a product!");
            }

            // Check if the provided QR code for the container does in fact reference an existing container
            if (!await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(containerQR))
            {
                throw new ArgumentException("The supplied QR-code for the container is not assigned to an existing container!");
            }

            // Check if the provided qr code for this product does not already belong to another product
            if (await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(productToCreate))
            {
                throw new ArgumentException("The QR code you supplied for this product is already in use for another product!");
            }

            // Check if the provided qr code for this product does not already belong to a container
            if (await _productReadService.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(productToCreate.QR))
            {
                throw new ArgumentException("The QR code you supplied for this product is already in use for a container!");
            }

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = productToCreate.Name,
                Amount = productToCreate.Amount,
                Description = productToCreate.Description,
                IsAvailable = productToCreate.IsAvailable,
                IsWorking = productToCreate.IsWorking,
                Picture = null,
                QR = productToCreate.QR,
                //ToDo: delete this attribute or make it dynamic/ meaningful
                ShortDescription = productToCreate.ShortDescription
            };

            _productRepository.CreateProduct(product);

            //var testContainer = await _containerRepository.GetContainerById(new Guid("3607245f-8475-46ad-98e9-04ffdd9d28bd"));
            var container = await _containerRepository.FindOneAsync(b => b.QR.Equals(containerQR));

            if (container == null)
            {
                throw new ArgumentException("Container could not be retrieved from database!");
            }

            //Todo: Error handling

            if (container.Products == null)
            {
                container.Products = new List<ContainerProduct>();
            }

            var containerProduct = new ContainerProduct
            {
                ContainerId = container.Id,
                ProductId = product.Id
            };

            container.Products.Add(containerProduct);

            var success = await _unitOfWork.CompleteAsync();

            return success > 0;
        }

        public async Task<bool> DeleteProductAsync(Guid productId)
        {
            var product = await _productRepository.GetAsync(productId);

            _productRepository.Remove(product);

            var databaseOperationResult = await _unitOfWork.CompleteAsync();

            return databaseOperationResult > 0;
        }

        public async Task<bool> RentProduct(Guid id)
        {
            if (id.Equals(Guid.Empty))
            {
                throw new ArgumentException("The Guid cannot be Empty!");
            }

            var success = await _productRepository.RentProduct(id);
            int databaseOperationSuccess = 0;

            if (success)
            {
                databaseOperationSuccess = await _unitOfWork.CompleteAsync();
            }

            return databaseOperationSuccess > 0;
        }

        public async Task<bool> ReturnProduct(Guid id)
        {
            var success = await _productRepository.ReturnProduct(id);
            var databaseOperationSuccess = await _unitOfWork.CompleteAsync();
            return databaseOperationSuccess > 0;
        }

        public async Task<bool> UpdateProductAsync(ProductDto productWithChanges)
        {
            _productRepository.UpdateProduct(productWithChanges);
            var databaseOperationResult = await _unitOfWork.CompleteAsync();

            return databaseOperationResult > 0;
        }
    }
}
