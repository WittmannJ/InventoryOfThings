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

namespace InventoryOfThings.Tests.UnitTests
{
    public class ProductWriteServiceTest
    {
        #region CreateProductAsync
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

            //act
            Func<Task> act = (
               async () => await productWriteService.CreateProductAsync(productToCreate, containerQR)
            );

            //act & assert
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }

        [Fact]
        //MethodName_StateUnderTest_ExpectedBehavior
        public async void CreateProductAsync_GivenProductObjectIsNotNullButContainerQRIsEmpty_ThrowsArgumentException()
        {
            //arrange
            var productToCreate = new ProductDto();
            var containerQR = Guid.Empty;

            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>().Object;

            IProductWriteService productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock);

            //act
            Func<Task> act = (
               async () => await productWriteService.CreateProductAsync(productToCreate, containerQR)
            );

            //act & assert
            await Assert.ThrowsAsync<ArgumentException>(act);
        }

        [Fact]
        //MethodName_StateUnderTest_ExpectedBehavior
        public async void CreateProductAsync_GivenProductIsNullButGuidIsValid_ThrowsArgumentNullException()
        {
            //arrange
            ProductDto productToCreate = null;
            var containerQR = Guid.NewGuid();

            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>().Object;

            IProductWriteService productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock);

            //act
            Func<Task> act = (
               async () => await productWriteService.CreateProductAsync(productToCreate, containerQR)
            );

            //act & assert
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }

        [Fact]
        public async void CreateProductAsync_GivenContainerQRIsAlreadyAssignedToAnExistingProduct_ThrowsArgumentException()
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

            //mock dependencies for ProductWriteService
            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            var productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock.Object);

            // act
            Func<Task> act = (
                async () => await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid())
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("You supplied a QR-code for the container that already belongs to a product!", exception.Message);
        }

        [Fact]
        public async void CreateProductAsync_GivenContainerQRIsNotAssignedToAContainer_ThrowsArgumentException()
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

            //mock dependencies for ProductWriteService
            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            var productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock.Object);

            // act
            Func<Task> act = (
                async () => await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid())
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("The supplied QR-code for the container is not assigned to an existing container!", exception.Message);
        }

        [Fact]
        public async void CreateProductAsync_GivenQRCodeForProductIsAlreadyAssignedToAnotherProduct_ThrowsArgumentException()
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

            //mock dependencies for ProductWriteService
            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });
            //CheckIfQRCodeIsAlreadyAssignedToAProduct
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<ProductDto>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            var productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock.Object);

            // act
            Func<Task> act = (
                async () => await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid())
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("The QR code you supplied for this product is already in use for another product!", exception.Message);
        }

        [Fact]
        public async void CreateProductAsync_GivenQRCodeForProductIsAlreadyAssignedToAContainer_ThrowsArgumentException()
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

            //mock dependencies for ProductWriteService
            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });
            //CheckIfQRCodeIsAlreadyAssignedToAProduct
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<ProductDto>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });



            var productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock.Object);

            // act
            Func<Task> act = (
                async () => await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid())
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("The QR code you supplied for this product is already in use for a container!", exception.Message);
        }

        [Fact]
        public async void CreateProductAsync_ContainerCouldNotBeRetrievedFromDatabase_ThrowsException()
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

            //mock dependencies for ProductWriteService
            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });
            //CheckIfQRCodeIsAlreadyAssignedToAProduct
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<ProductDto>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });



            var productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock.Object);

            // act
            Func<Task> act = (
                async () => await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid())
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("The QR code you supplied for this product is already in use for a container!", exception.Message);
        }

        [Fact]
        public async void CreateProductAsync_ContainerCouldNotBeFoundByContainerQRCode_ThrowsArgumentException()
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

            //mock dependencies for ProductWriteService
            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });
            //CheckIfQRCodeIsAlreadyAssignedToAProduct
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<ProductDto>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>())).Returns(async () =>
            {
                await Task.Yield();
                return null;
            });

            var productWriteService = new ProductWriteService(uow, containerRepoMock.Object, productRepo, productReadServiceMock.Object);

            // act
            Func<Task> act = (
                async () => await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid())
            );

            // Assert Container could not be retrieved from database!
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("Container could not be retrieved from database!", exception.Message);
        }

        [Fact]
        public async void CreateProductAsync_ModificationCouldNotBeSafedOnTheDatabase_ReturnFalse()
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

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });
            //CheckIfQRCodeIsAlreadyAssignedToAProduct
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<ProductDto>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>())).Returns(async () =>
            {
                await Task.Yield();
                return new Container();
            });

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 0;
            });

            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepo, productReadServiceMock.Object);

            // Assert
            Assert.False(await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid()));
        }

        [Fact]
        public async void CreateProductAsync_ModificationsWereSuccessfullySavedOnTheDatabase_ReturnTrue()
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

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            // mock the method GetProductByQRAsync so that it returns an instance of ProductDto and not null
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });
            //CheckIfQRCodeIsAlreadyAssignedToAProduct
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<ProductDto>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>())).Returns(async () =>
            {
                await Task.Yield();
                return new Container();
            });

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepo, productReadServiceMock.Object);

            // act
            Assert.True(await productWriteService.CreateProductAsync(testProduct, Guid.NewGuid()));
        }
        #endregion

        #region RentProductTests
        [Fact]
        public async void RentProduct_GivenGuidIsEmpty_ThrowsArgumentException()
        {
            // Arrange
            var testGuid = Guid.Empty;

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            // act
            Func<Task> act = (
                async () => await productWriteService.RentProduct(testGuid)
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("The Guid cannot be Empty!", exception.Message);
        }

        //public async Task<bool> RentProduct(Guid id)
        //{
        //    var success = await _productRepository.RentProduct(id);
        //    int databaseOperationSuccess = 0;

        //    if (success)
        //    {
        //        databaseOperationSuccess = await _unitOfWork.CompleteAsync();
        //    }

        //    return databaseOperationSuccess > 0;
        //}

        [Fact]
        public async void RentProduct_RentProductOperatioFromProductRepoWasNotSuccessfull_ReturnFalse()
        {
            // Arrange
            var testGuid = Guid.NewGuid();

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.RentProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            // Act + Assert
            Assert.False(await productWriteService.RentProduct(testGuid));
        }

        [Fact]
        public async void RentProduct_SaveChangesOnDatabaseFailed_ReturnFalse()
        {
            // Arrange
            var testGuid = Guid.NewGuid();

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.RentProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 0;
            });

            // Act + Assert
            Assert.False(await productWriteService.RentProduct(testGuid));
        }

        [Fact]
        public async void RentProduct_GuidNotEmptyAndRentProductSuccessfullyAndChangesWereMadeSuccessfullyOnDatabase_ReturnTrue()
        {
            // Arrange
            var testGuid = Guid.NewGuid();

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.RentProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            // Act + Assert
            Assert.True(await productWriteService.RentProduct(testGuid));
        }
        #endregion
    }
}
