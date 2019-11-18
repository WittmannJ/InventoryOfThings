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
            if (productToCreate == null || containerQR.Equals(Guid.Empty))
            {
                throw new ArgumentNullException();
            }

            //was kann schiefgehen?

            //2. man gibt die guid eines produkts an ...und zerstört damit die komplette db auf ewig

            //3. die containerQR gehört weder zu einem produkt noch zu einem Container
            var existingProductWithContainerQR = await _productReadService.GetProductByQRAsync(containerQR);

            if (existingProductWithContainerQR != null)
            {
                throw new ArgumentException("You supplied a QR-code for the container that already belongs to a product! Please kill yourself with a rusty razor!");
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
                return false;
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
