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

        public Task<bool> CreateProductAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteProductAsync(ProductDto productId)
        {
            throw new NotImplementedException();
        }

        public async Task<int> GetCountOfProducts()
        {
            var countOfProducts = await _productRepository.GetCount();
            return countOfProducts; 
        }

        public Task<ProductDto> GetProductByIdAsync(ProductDto productId)
        {
            throw new NotImplementedException();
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

        public Task<bool> UpdateProductAsync(ProductDto productToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
