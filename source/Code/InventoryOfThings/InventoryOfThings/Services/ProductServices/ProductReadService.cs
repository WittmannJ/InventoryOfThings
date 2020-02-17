using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GridMvc.Server;
using GridShared;
using GridShared.Utility;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace InventoryOfThings.Services.ProductServices
{
    public class ProductReadService : GenericProductService, IProductReadService 
    {
        public ProductReadService(IUnitOfWork uow, IContainerRepository containerRepository, IProductRepository productRepository) : base(uow, containerRepository, productRepository)
        {
        }

        public async Task<bool> CheckIfQRCodeIsAlreadyAssignedToAContainer(Guid? productQR)
        {
            if (productQR == null)
                return false;

            if (productQR.Equals(Guid.Empty))
                return false;
            
            return await _containerRepository.CheckExistanceByQR(productQR);
        }

        public async Task<bool> CheckIfQRCodeIsAlreadyAssignedToAProduct(Guid productQR)
        {
            if (productQR.Equals(Guid.Empty))
            {
                return false;
            }

            return await _productRepository.CheckExistanceByQR(productQR);
        }

        public async Task<bool> CheckIfQRCodeIsAlreadyAssignedToAProduct(ProductDto productToCreate)
        {
            if (productToCreate == null)
                throw new ArgumentNullException();

            if (productToCreate.QR == null)
                return false;

            if (productToCreate.QR.Equals(Guid.Empty))
                return false;

            return await _productRepository.CheckExistanceByQR(productToCreate.QR);
        }

        public async Task<bool> CheckIfQRCodeIsAlreadyAssignedToAProduct(ProductCreateDto productToCreate)
        {
            if (productToCreate == null)
                throw new ArgumentNullException();

            if (productToCreate.QR == null)
                return false;

            if (productToCreate.QR.Equals(Guid.Empty))
                return false;

            return await _productRepository.CheckExistanceByQR(productToCreate.QR);
        }

        /// <summary>
        /// Gets the corresponding container from the db and creates the location information based on the parents of the container
        /// </summary>
        /// <param name="productId"> Guid of the product of which the location information is needed </param>
        /// <returns> location of the specific product </returns>
        public async Task<string> GetLocationOfProduct(Guid productId)
        {
            if (productId.Equals(Guid.Empty))
            {
                throw new ArgumentException("Product id cannot be empty!");
            }

            string locationOfProduct = "";

            var container = await _containerRepository.GetContainerByProductId(productId);

            while (container != null)
            {
                if (string.IsNullOrEmpty(locationOfProduct))
                {
                    locationOfProduct = container.Name;
                }
                else
                {
                    locationOfProduct = locationOfProduct + " - " + container.Name;
                }

                if (container.ParentID == null)
                {
                    break;
                }
                container = await _containerRepository.GetContainerById((Guid)container.ParentID);
            }

            return locationOfProduct;
        }

        public async Task<bool> CheckIfQRCodeIsNotAlreadyAssignedToAContainer(Guid? productQR)
        {
            if (productQR == null)
                return true;

            if (productQR.Equals(Guid.Empty))
                return true;

            return !(await _containerRepository.CheckExistanceByQR(productQR));
        }

        public async Task<ContainerDto> GetContainerByProductId(Guid productId)
        {
            if (productId.Equals(Guid.Empty))
            {
                throw new ArgumentException("Product id cannot be empty!");
            }

            var allAvailableContainer = await _containerRepository.GetAllContainers();

            if (allAvailableContainer == null || allAvailableContainer.Count == 0)
            {
                throw new ArgumentException("No containers available in the database");
            }

            ContainerDto resultContainerDto = new ContainerDto();

            foreach (Container container in allAvailableContainer)
            {
                if (container.Products == null || container.Products.Count == 0)
                {
                    continue;
                }

                foreach (ContainerProduct productsOfContainer in container.Products)
                {
                    if (productsOfContainer.ProductId == productId)
                    {
                        resultContainerDto.Id = container.Id;
                        resultContainerDto.Description = container.Description;
                        resultContainerDto.Name = container.Name;
                        resultContainerDto.ParentID = container.ParentID;
                        resultContainerDto.QR = container.QR;
                        resultContainerDto.ShortDescription = container.ShortDescription;
                        return resultContainerDto;
                    }
                }
            }

            return null;
        }

        public async Task<int> GetCountOfProducts()
        {
            var countOfProducts = await _productRepository.GetCountAsync();
            return countOfProducts;
        }

        public async Task<ProductDto> GetProductByIdAsync(Guid productId)
        {
            if(productId.Equals(Guid.Empty))
            {
                throw new ArgumentException("The Guid cannot be Empty!");
            }

            var productFromDatabase = await _productRepository.GetAsync(productId);

           /* if (productFromDatabase == null)
            {
                return null;
            }*/

            if (productFromDatabase == null)
            {
                throw new ArgumentNullException("The referenced is null!");
            }

            var product = new ProductDto
            {
                Name = productFromDatabase.Name,
                Id = productFromDatabase.Id,
                AmountAvailable = productFromDatabase.AmountAvailable,
                AmountRent = productFromDatabase.AmountRent,
                Description = productFromDatabase.Description,
                IsAvailable = productFromDatabase.IsAvailable,
                IsWorking = productFromDatabase.IsWorking,
                Picture = productFromDatabase.Picture,
                QR = productFromDatabase.QR,
                LastCheckedOn = productFromDatabase.LastCheckedOn,
                ShortDescription = productFromDatabase.ShortDescription
            };

            return product;
        }

        public async Task<ProductEditDto> GetEditProductByIdAsync(Guid productId)
        {
            if (productId.Equals(Guid.Empty))
            {
                throw new ArgumentException("The Guid cannot be Empty!");
            }

            var productFromDatabase = await _productRepository.GetAsync(productId);

            /* if (productFromDatabase == null)
             {
                 return null;
             }*/

            if (productFromDatabase == null)
            {
                throw new ArgumentNullException("The referenced is null!");
            }

            var product = new ProductEditDto
            {
                Name = productFromDatabase.Name,
                Id = productFromDatabase.Id,
                AmountAvailable = productFromDatabase.AmountAvailable,
                AmountRent = productFromDatabase.AmountRent,
                Description = productFromDatabase.Description,
                IsAvailable = productFromDatabase.IsAvailable,
                IsWorking = productFromDatabase.IsWorking,
                Picture = productFromDatabase.Picture,
                QR = productFromDatabase.QR,
                LastCheckedOn = productFromDatabase.LastCheckedOn,
                ShortDescription = productFromDatabase.ShortDescription
            };

            return product;
        }

        public async Task<ProductDto> GetProductByQRAsync(Guid qrCode)
        {
            if (qrCode.Equals(Guid.Empty))
            {
                throw new ArgumentException("QR code cannot be empty!");
            }

            var product = await _productRepository.FindOneAsync(b => b.QR.Equals(qrCode));

            if (product != null)
            {
                var productDTO = new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    AmountAvailable = product.AmountAvailable,
                    AmountRent = product.AmountRent,
                    Description = product.Description,
                    IsAvailable = product.IsAvailable,
                    IsWorking = product.IsWorking,
                    Picture = product.Picture,
                    QR = product.QR,
                    LastCheckedOn = product.LastCheckedOn,
                    //ToDo: delete this attribute or make it dynamic/ meaningful
                    ShortDescription = product.ShortDescription
                };
                return productDTO;
            }
            return null;
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            List<ProductDto> products = new List<ProductDto>();

            var productsFromDatabase = await _productRepository.GetAllAsync();

            try
            {
                foreach (Product productFromDatabase in productsFromDatabase)
                {
                    //Id, Name, IsWorking, ShortDescription, IsAvailable, Amount
                    var productDtoToAdd = new ProductDto
                    {
                        Id = productFromDatabase.Id,
                        Name = productFromDatabase.Name,
                        IsWorking = productFromDatabase.IsWorking,
                        Description = productFromDatabase.Description,
                        ShortDescription = productFromDatabase.ShortDescription,
                        IsAvailable = productFromDatabase.IsAvailable,
                        AmountAvailable = productFromDatabase.AmountAvailable,
                        AmountRent = productFromDatabase.AmountRent,
                        LastCheckedOn = productFromDatabase.LastCheckedOn,
                        Location = await GetLocationOfProduct(productFromDatabase.Id)
                    };
                    products.Add(productDtoToAdd);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return products;
        }

        /// <summary>
        /// Creates a GridServer for ProductDtos with specific configurations and returns the item to display.
        /// </summary>
        /// <param name="columns"> Specific columns which should be displayed </param>
        /// <param name="query"> Specific query</param>
        /// <returns> List of ProductDtos which should be displayed </returns>
        public async Task<ItemsDTO<ProductDto>> GetProductsGridRowsAsync(Action<IGridColumnCollection<ProductDto>> columns,
            QueryDictionary<StringValues> query)
        {
            var server = new GridServer<ProductDto>(await GetProductsAsync(), new QueryCollection(query),
                    true, "productsGrid", columns, 6)
                .Sortable()
                .Filterable()
                .SetStriped(true)
                .WithMultipleFilters()
                .WithGridItemsCount()
                .Searchable(true, false)
                .ChangePageSize(true);

            // return items to displays
            return server.ItemsToDisplay;
        }
    }
}
