using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Services;
using InventoryOfThings.Services.ProductServices;
using InventoryOfThings.Shared;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using ContainerDto = InventoryOfThings.Shared.ContainerDto;

namespace InventoryOfThings.Tests.UnitTests
{

    public class ProductReadServiceTest
    {
        #region GetProductsAsync

        [Fact]
        public async void GetProductsAsync_CheckIfReturnValueIsListFromProductDto()
        {
            var uow = new Mock<IUnitOfWork>();
            var containerRepo = new Mock<IContainerRepository>();
            var productRepo = new Mock<IProductRepository>();
            var productReadService = new ProductReadService(uow.Object, containerRepo.Object, productRepo.Object);

            
            productRepo.Setup(x => x.GetAllAsync())
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new List<Product>();
                });

            List<ProductDto> products = await productReadService.GetProductsAsync();

            Assert.IsType<List<ProductDto>>(products);
        }

        [Fact]
        public async void GetProductsAsync_ThereIsOneProductInTheDatabase_returnsListOfProductDtosWithOneElement()
        {
            var uow = new Mock<IUnitOfWork>();
            var containerRepo = new Mock<IContainerRepository>();
            var productRepo = new Mock<IProductRepository>();
            var productReadService = new ProductReadService(uow.Object, containerRepo.Object, productRepo.Object);


            productRepo.Setup(x => x.GetAllAsync())
                .Returns(async () =>
                {
                    await Task.Yield();
                    var listOfProducts = new List<Product>();
                    listOfProducts.Add(new Product());
                    return listOfProducts;
                });

            //act
            var countOfElements = (await productReadService.GetProductsAsync()).Count;

            //assert
            Assert.Equal(1, countOfElements);
        }


        #endregion
    }
}
