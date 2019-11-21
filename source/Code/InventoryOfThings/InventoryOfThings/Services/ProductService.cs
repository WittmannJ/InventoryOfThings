using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;

namespace InventoryOfThings.Services
{
    public class ProductService : IProductService
    {

        private readonly IProductRepository _productRepository;
        private readonly IContainerRepository _containerRepository;
        

        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork uow, IContainerRepository containerRepository, IProductRepository productRepository)
        {
            _productRepository = productRepository;
            _unitOfWork = uow;
            _containerRepository = containerRepository;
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
            var existingProductWithContainerQR = await GetProductByQRAsync(containerQR);

            if(existingProductWithContainerQR != null)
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

             

            if(container == null)
            {
                return false;
            }

            //Todo: Error handling

            if(container.Products == null)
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

        public async Task<int> GetCountOfProducts()
        {
            var countOfProducts = await _productRepository.GetCountAsync();
            return countOfProducts; 
        }

        public async Task<ProductDto> GetProductByIdAsync(Guid productId)
        {
            var productFromDatabase = await _productRepository.GetAsync(productId);

            if (productFromDatabase == null)
            {
                return null;
            }

            var product = new ProductDto
            {
                Name = productFromDatabase.Name,
                Id = productFromDatabase.Id,
                Amount = productFromDatabase.Amount,
                Description = productFromDatabase.Description,
                IsAvailable = productFromDatabase.IsAvailable,
                IsWorking = productFromDatabase.IsWorking,
                Picture = productFromDatabase.Picture,
                QR = productFromDatabase.QR,
                ShortDescription = productFromDatabase.ShortDescription
            };

            return product;
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            List<ProductDto> products = new List<ProductDto>();

            var productsFromDatabase = await _productRepository.GetAllAsync();

            foreach(Product productFromDatabase in productsFromDatabase)
            {
                //Id, Name, IsWorking, ShortDescription, IsAvailable, Amount
                var productDtoToAdd = new ProductDto
                {
                    Id = productFromDatabase.Id,
                    Name = productFromDatabase.Name,
                    IsWorking = productFromDatabase.IsWorking,
                    ShortDescription = productFromDatabase.ShortDescription,
                    IsAvailable = productFromDatabase.IsAvailable,
                    Amount = productFromDatabase.Amount
                };
                products.Add(productDtoToAdd);

            }
           
            return products;
        }

        public async Task<bool> RentProduct(Guid id)
        {

            //check if a valid studentcard lies on the scanner

            //create pop-up which informs the user to place his/her card on the scanner
            //[optional] automatically close pop-up once a valid card is placed on the scanner
            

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

        public async Task<ProductDto> GetProductByQRAsync(Guid qrCode)
        {
            var product = await _productRepository.FindOneAsync(b => b.QR.Equals(qrCode));

            if (product != null)
            {
                var productDTO = new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Amount = product.Amount,
                    Description = product.Description,
                    IsAvailable = product.IsAvailable,
                    IsWorking = product.IsWorking,
                    Picture = product.Picture,
                    QR = product.QR,
                    //ToDo: delete this attribute or make it dynamic/ meaningful
                    ShortDescription = product.ShortDescription
                };
                return productDTO;
            }
            return null;
         
        }

        public async Task<ContainerDto> GetContainerByProductId(Guid productId)
        {
            Container containerResult = null;

            foreach (var e in await _containerRepository.GetAllContainers())
            {
                foreach (var item in e.Products)
                {
                    if (item.ProductId.Equals(productId))
                    {
                        containerResult = e;
                        break;
                    }
                }
            }

            if(containerResult == null)
            {
                return null;
            }

            return new ContainerDto()
            {
                Id = containerResult.Id,
                Description = containerResult.Description,
                Name = containerResult.Name,
                ParentID = containerResult.ParentID,
                QR = containerResult.QR,
                ShortDescription = containerResult.ShortDescription
            };
        }

        public async Task<bool> AddProductToContainer(Guid productId, Guid containerQR)
        {
            if(productId == null || containerQR == null)
            {
                return false;
            }

            var product = await _productRepository.FindOneAsync(product => product.Id.Equals(productId));
            if(product == null)
            {
                return false;
            }

            var container = await _containerRepository.FindOneAsync(container => container.QR.Equals(containerQR));
            if(container == null)
            {
                return false;
            }

            var oldContainerDto = await GetContainerByProductId(productId);
            if(oldContainerDto == null)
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
    }
}
