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

        /// <summary>
        /// Adds the Product with the given productID to the Container with the given ContainerQR.
        /// The "old" Relationship from the Product to the "old" Container will be deleted.
        /// </summary>
        /// <param name="productId">GUID of the related product.</param>
        /// <param name="containerQR">QR Code (GUID) of the new Container to which the product should be assigned.</param>
        /// <returns>True, if whole process was successfully otherwise false</returns>
        public async Task<bool> AddProductToContainer(Guid productId, Guid containerQR)
        {
            if (productId.Equals(Guid.Empty))
            {
                throw new ArgumentException("Product Id cannot be empty!");
            }

            if (containerQR.Equals(Guid.Empty))
            {
                throw new ArgumentException("Container QR cannot be empty!");
            }

            var product = await _productRepository.FindOneAsync(product => product.Id.Equals(productId));
            
            if (product == null)
            {
                throw new ArgumentNullException();
            }

            var container = await _containerRepository.FindOneAsync(container => container.QR.Equals(containerQR));
            
            if (container == null)
            {
                throw new ArgumentNullException();
            }

            var oldContainerDto = await _productReadService.GetContainerByProductId(productId);
            
            if (oldContainerDto == null)
            {
                throw new ArgumentNullException();
            }

            Container oldContainer = await _containerRepository.GetContainerById(oldContainerDto.Id);

            if (oldContainer == null)
            {
                throw new ArgumentNullException();
            }

            if (!RemoveProductFromContainer(ref oldContainer, productId))
            {
                throw new ArgumentException("Product could not be deleted from old container");
            }

            var containerProduct = new ContainerProduct
            {
                ProductId = productId,
                ContainerId = container.Id
            };

            if (container.Products == null)
            {
                container.Products = new List<ContainerProduct>();
            }

            container.Products.Add(containerProduct);
            
            var success = await _unitOfWork.CompleteAsync();

            return success > 0;
        }

        /// <summary>
        /// Delete the relationship between the given container and product (queried by productId)
        /// </summary>
        /// <param name="container">Container object from which the product should be deleted</param>
        /// <param name="productId">ProductId from the related Product</param>
        /// <returns>True, if the process was successfully otherwise false.</returns>
        public bool RemoveProductFromContainer(ref Container container, Guid productId)
        {
            if (container == null)
            {
                throw new ArgumentNullException();
            }

            if (productId.Equals(Guid.Empty))
            {
                throw new ArgumentException("Product Id cannot be empty!");
            }

            if (container.Products == null)
            {
                throw new ArgumentNullException();
            }

            return container.Products.Remove(container?.Products.FirstOrDefault(b => b.ProductId.Equals(productId)));
        }

        public async Task<bool> CreateProductAsync(ProductCreateDto productToCreate, Guid containerQR)
        {
            if (productToCreate == null)
            {
                throw new ArgumentNullException("The Product must contain a value");
            }

            if (containerQR.Equals(Guid.Empty))
            {
                throw new ArgumentException("The Guid cannot be Empty!");
            }

            if (containerQR.Equals(productToCreate.QR))
            {
                throw new ArgumentException("The QR-Code for the Product cannot be the same as the QR-Code for the container!");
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
            if (!(await _productReadService.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(productToCreate.QR)))
            {
                throw new ArgumentException("The QR code you supplied for this product is already in use for a container!");
            }

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = productToCreate.Name,
                AmountAvailable = productToCreate.AmountAvailable,
                AmountRent = productToCreate.AmountRent,
                Description = productToCreate.Description,
                IsAvailable = productToCreate.IsAvailable,
                IsWorking = productToCreate.IsWorking,
                Picture = null,
                QR = productToCreate.QR,
                LastCheckedOn = productToCreate.LastCheckedOn,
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
            if (productId.Equals(Guid.Empty))
            {
                throw new ArgumentException();
            }
            var product = await _productRepository.GetAsync(productId);

            if(product == null)
            {
                throw new ArgumentException();
            }

            _productRepository.Remove(product);

            var databaseOperationResult = await _unitOfWork.CompleteAsync();

            return databaseOperationResult > 0;
        }

        public async Task<bool> ReturnProduct(Guid id, int amountToReturn)
        {
            if (id.Equals(Guid.Empty))
            {
                throw new ArgumentException("The Guid cannot be Empty!");
            }

            if (amountToReturn < 0 || amountToReturn == 0)
            {
                throw new ArgumentException("The amount of the products to rent is not valid!");
            }

            var success = await _productRepository.ReturnProduct(id, amountToReturn);
            int databaseOperationSuccess = 0;

            if (success)
            {
                databaseOperationSuccess = await _unitOfWork.CompleteAsync();
            }

            return databaseOperationSuccess > 0;
        }

        public async Task<bool> RentProduct(Guid id, int amountToRent)
        {
            if (id.Equals(Guid.Empty))
            {
                throw new ArgumentException("The Guid cannot be Empty!");
            }

            if (amountToRent < 0 || amountToRent == 0)
            {
                throw new ArgumentException("The amount of the products to rent is not valid!");
            }

            var success = await _productRepository.RentProduct(id, amountToRent);
            int databaseOperationSuccess = 0;

            if (success)
            {
                databaseOperationSuccess = await _unitOfWork.CompleteAsync();
            }

            return databaseOperationSuccess > 0;
        }

        public async Task<bool> UpdateProductAsync(ProductEditDto productWithChanges)
        {
            _productRepository.UpdateProduct(productWithChanges);
            var databaseOperationResult = await _unitOfWork.CompleteAsync();

            return databaseOperationResult > 0;
        }
    }
}
