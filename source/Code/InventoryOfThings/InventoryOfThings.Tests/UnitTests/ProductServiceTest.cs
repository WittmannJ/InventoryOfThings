using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Services;
using InventoryOfThings.Shared;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace InventoryOfThings.Tests.UnitTests
{
    public class ProductServiceTest
    {
        [Fact]
        public void Test1_Justtestingtrue_True()
        {
            var test = true;

            Assert.True(test);
        }

        [Theory]
        [InlineData(null, null)]
        //MethodName_StateUnderTest_ExpectedBehavior
        public async void CreateProductAsync_GivenProductObjectIsNull_ThrowsArgumentNullException(ProductDto productToCreate, Guid containerQR)
        {
            //arrange
            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;

            ProductService productService = new ProductService(uow, containerRepo, productRepo);

            //act <- falsch Error
            //Action act = ( 
            //   async () => await productService.CreateProductAsync(productToCreate, containerQR) 
            //);

            //assert
            Assert.Throws<ArgumentNullException>();
        }
    }
}
