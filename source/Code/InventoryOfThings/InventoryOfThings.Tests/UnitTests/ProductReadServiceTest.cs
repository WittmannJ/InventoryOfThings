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
        #region GetProductByIdAsync
        [Fact]
        public async void GetProductByIdAsync_GivenGuidIsEmpty_ThrowsArgumentException()
        {
            // Arrange
            var testGuid = Guid.Empty;

            //mock dependencies for ProductReadService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadService = new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            // act
            Func<Task> act = (
                async () => await productReadService.GetProductByIdAsync(testGuid)
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("The Guid cannot be Empty!", exception.Message);

        }

        [Fact]
        public async void GetProductByIdAsync_ProductReferenceIsNull_ThrowsArgumentNullException()
        {
            var testGuid = Guid.NewGuid();

            //mock dependencies for ProductReadService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadService = new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x => x.GetAsync(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return null;
                });

            // act
            Func<Task> act = (
                async () => await productReadService.GetProductByIdAsync(testGuid)
            );

            // Assert
            /*var exception = await Assert.ThrowsAsync<ArgumentNullException>(act);
            Assert.Equal("The referenced Product is null!", exception.Message);*/
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }

        [Fact]
        public async void GetProductByIdAsync_CheckIfReturnValueIsFromTypeProductDto()
        {
            var testGuid = Guid.NewGuid();

            //mock dependencies for ProductReadService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadService = new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x => x.GetAsync(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product();
                });

            // act
            ProductDto productFromDatabse = await productReadService.GetProductByIdAsync(testGuid);

            Assert.IsType<ProductDto>(productFromDatabse);
        }
        #endregion
    }
}
