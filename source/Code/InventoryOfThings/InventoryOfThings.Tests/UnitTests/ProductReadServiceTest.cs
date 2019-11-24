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

        public async void GetProductsAsync_CheckIfReturnValueIsListFromProductDto()
        {
            var uow = new Mock<IUnitOfWork>();
            var containerRepo = new Mock<IContainerRepository>();
            var productRepo = new Mock<IProductRepository>();
            var productReadService = new ProductReadService(uow.Object, containerRepo.Object, productRepo.Object);


        }
        


        #endregion
    }
}
