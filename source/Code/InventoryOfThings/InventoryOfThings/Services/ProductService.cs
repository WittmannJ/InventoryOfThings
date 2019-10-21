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

        public ProductService(IUnitOfWork uow)
        {
            _productRepository = uow.Products;
        }

        public async Task<bool> CreateProductAsync(ProductDto productToCreate)
        {
            var newProductId = Guid.NewGuid();
            var product = new Product
            {
                Id = newProductId,
                Name = productToCreate.Name,
                Amount = productToCreate.Amount,
                Description = productToCreate.Description,
                IsAvailable = productToCreate.IsAvailable,
                IsWorking = productToCreate.IsWorking,
                ParentId = productToCreate.ParentId,
                Picture = null,
                QR = productToCreate.QR,
                //ToDo: delete this attribute or make it dynamic/ meaningful
                Parent = null,
                ShortDescription = productToCreate.ShortDescription
            };

            var success = await _productRepository.CreateProduct(product);

            return success;

        }

        public Task<bool> DeleteProductAsync(Guid productId)
        {
            throw new NotImplementedException();
        }

        public async Task<int> GetCountOfProducts()
        {
            var countOfProducts = await _productRepository.GetCount();
            return countOfProducts; 
        }

        public async Task<ProductDto> GetProductByIdAsync(Guid productId)
        {
            var productFromDatabase = await _productRepository.Get(productId);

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
                DiscriminatorValue = productFromDatabase.DiscriminatorValue,
                IsAvailable = productFromDatabase.IsAvailable,
                IsWorking = productFromDatabase.IsWorking,
                ParentId = productFromDatabase.ParentId,
                Picture = productFromDatabase.Picture,
                QR = productFromDatabase.QR,
                ShortDescription = productFromDatabase.ShortDescription
            };

            return product;
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            List<ProductDto> products = new List<ProductDto>();

            var productsFromDatabase = await _productRepository.GetAll();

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
            var success = await _productRepository.RentProduct(id);
            return success;
        }

        public async Task<bool> ReturnProduct(Guid id)
        {
            var success = await _productRepository.ReturnProduct(id);
            return success;
        }

        public Task<bool> UpdateProductAsync(ProductDto productToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
