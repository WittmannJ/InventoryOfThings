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
        #region getCountOfProducts
        [Fact]
        public async void getCountOfProducts_ProductCountSuccessfullyReturned_ReturnTrue()
        {           
            //mock dependencies for ProductReadService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            var productReadService = new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x => x.GetCountAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 0;
            });

            var result = await productReadService.GetCountOfProducts();

            // Act + Assert
            Assert.Equal(0, result);
        }
        #endregion

    }
}
