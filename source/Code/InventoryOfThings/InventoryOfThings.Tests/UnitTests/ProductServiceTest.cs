using InventoryOfThings.Data.Core;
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

            var productReadServiceMock = new Mock<IProductReadService>().Object;

            IProductWriteService productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock);

            //act <- falsch Error
            Func<Task> act = (
               async () => await productWriteService.CreateProductAsync(productToCreate, containerQR)
            );

            //act & assert
            await Assert.ThrowsAsync<ArgumentNullException>( act);
        }

        [Fact]
        public async void CreateProductAsync_GivenContainerQRBelongsToAnExistingProduct_ThrowsArgumentException()
        {

            // Arrange

            var testProduct = new ProductDto
            {
                Id = Guid.NewGuid(),
                Amount = 1,
                Description = "test",
                IsAvailable = true,
                IsWorking = true,
                Name = "Andi's reindeer",
                ShortDescription = "testkurz",
                QR = Guid.NewGuid()
            };

            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            productReadServiceMock.Setup(x => x.GetProductByQRAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new ProductDto();
            });

            var productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock.Object);


            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null

            //var test = await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid());



            // act

            Func<Task> act = (
                async () => await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid())
            );

            // Assert

            await Assert.ThrowsAsync<ArgumentException>(act);



        }
    }
}
