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
    public class ProductWriteServiceTest
    {
        #region CreateProductAsync

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        /// <param name="productToCreate"></param>
        /// <param name="containerQR"></param>
        [Theory]
        [InlineData(null, null)]
        //MethodName_StateUnderTest_ExpectedBehavior
        public async void CreateProductAsync_GivenProductObjectIsNull_ThrowsArgumentNullException(ProductCreateDto productToCreate, Guid containerQR)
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

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        //MethodName_StateUnderTest_ExpectedBehavior
        public async void CreateProductAsync_GivenProductObjectIsNotNullButContainerQRIsEmpty_ThrowsArgumentException()
        {
            //arrange
            var productToCreate = new ProductCreateDto();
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

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        //MethodName_StateUnderTest_ExpectedBehavior
        public async void CreateProductAsync_GivenProductIsNullButGuidIsValid_ThrowsArgumentNullException()
        {
            //arrange
            ProductCreateDto productToCreate = null;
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

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        public async void CreateProductAsync_GivenContainerQRIsAlreadyAssignedToAnExistingProduct_ThrowsArgumentException()
        {
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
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

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        public async void CreateProductAsync_GivenContainerQRIsNotAssignedToAContainer_ThrowsArgumentException()
        {
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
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

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        public async void CreateProductAsync_GivenQRCodeForProductIsAlreadyAssignedToAnotherProduct_ThrowsArgumentException()
        {
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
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
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<ProductCreateDto>())).Returns(async () =>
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

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        public async void CreateProductAsync_GivenQRCodeForProductIsAlreadyAssignedToAContainer_ThrowsArgumentException()
        {
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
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
                return false;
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

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CreateProductAsync_ContainerCouldNotBeRetrievedFromDatabase_ThrowsException()
        {
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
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
            Assert.Contains("Container could not be retrieved from database!", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CreateProductAsync_ContainerCouldNotBeFoundByContainerQRCode_ThrowsArgumentException()
        {
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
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
                return true;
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

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CreateProductAsync_ModificationCouldNotBeSafedOnTheDatabase_ReturnFalse()
        {
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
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
                return true;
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

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CreateProductAsync_ModificationsWereSuccessfullySavedOnTheDatabase_ReturnTrue()
        {
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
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
                return true;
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

        [Fact]
        public async void CreateProductAsync_GivenQRCodeForProductIsTheSameAsTheQRCodeForItsAssignedContainer_ThrowsArgumentException()
        {

            var sameQRCodeForProductAndContainer = Guid.NewGuid();
            // Arrange
            var testProduct = new ProductCreateDto
            {
                Id = Guid.NewGuid(),
                AmountAvailable = 1,
                AmountRent = 0,
                Description = "test",
                IsAvailable = true,
                IsWorking = true,
                Name = "Andi's reindeer",
                ShortDescription = "testkurz",
                QR = sameQRCodeForProductAndContainer
            };

            //mock dependencies for ProductWriteService
            var uow = new Mock<IUnitOfWork>().Object;
            var containerRepo = new Mock<IContainerRepository>().Object;
            var productRepo = new Mock<IProductRepository>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            var productWriteService = new ProductWriteService(uow, containerRepo, productRepo, productReadServiceMock.Object);

            // act
            Func<Task> act = (
                async () => await productWriteService.CreateProductAsync(testProduct, sameQRCodeForProductAndContainer)
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("The QR-Code for the Product cannot be the same as the QR-Code for the container!", exception.Message);
        }


        #endregion

        #region AddProductToContainer

        /// <summary>
        /// Test aus Userpersperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_ProductIdIsEmptyContainerQRIsValid_ThrowsArgumentException()
        {
            //arrange
            var productId = Guid.Empty;
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("Product Id cannot be empty!", exception.Message);
        }

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_ProductIdIsValidContainerQRIsEmpty_ThrowsArgumentException()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.Empty;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("Container QR cannot be empty!", exception.Message);
        }

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_ProductIdAndContainerQRIsEmpty_ThrowsArgumentException()
        {
            //arrange
            var productId = Guid.Empty;
            var containerQR = Guid.Empty;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            await Assert.ThrowsAsync<ArgumentException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_QueriedProductFromRepositoryIsNull_ThrowsArgumentNullException()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
            {
                await Task.Yield();
                return null;
            });

            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_QueriedContainerFromRepositoryIsNull_ThrowsArgumentNullException()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product();
                });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return null;
                });

            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_QueriedOldContainerDtoByProductIdFromProductReadServiceIsNull_ThrowsArgumentNullException()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product();
                });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container();
                });

            productReadServiceMock.Setup(x => x.GetContainerByProductId(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return null;
                });

            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_QueriedOldContainerByProductIdFromContainerRepoIsNull_ThrowsArgumentNullException()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product();
                });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container();
                });

            productReadServiceMock.Setup(x => x.GetContainerByProductId(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new ContainerDto();
                });

            containerRepoMock.Setup(x => x.GetContainerById(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return null;
                });

            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_ProductIsNull_ThrowArgumentNullException()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product();
                });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container();
                });

            productReadServiceMock.Setup(x => x.GetContainerByProductId(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new ContainerDto();
                });

            containerRepoMock.Setup(x => x.GetContainerById(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container();
                });

            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }


        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_AssociatedProductCouldNotBeDeletedFromOldContainer_ReturnTrue()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product();
                });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container();
                });

            productReadServiceMock.Setup(x => x.GetContainerByProductId(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new ContainerDto();
                });

            containerRepoMock.Setup(x => x.GetContainerById(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container()
                    {
                        Products = new List<ContainerProduct>()
                    };
                });


            //act
            Func<Task> act = (
                async () => await productWriteService.AddProductToContainer(productId, containerQR)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("Product could not be deleted from old container", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_SaveChangesWasSuccessful_ReturnTrue()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product();
                });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container();
                });

            productReadServiceMock.Setup(x => x.GetContainerByProductId(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new ContainerDto();
                });

            containerRepoMock.Setup(x => x.GetContainerById(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container()
                    {
                        Products = new List<ContainerProduct>()
                        {
                            new ContainerProduct()
                            {
                                ProductId = productId
                            }
                        }
                    };
                });

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            // Act + Assert
            Assert.True(await productWriteService.AddProductToContainer(productId, containerQR));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void AddProductToContainer_SaveChangesFailed_ReturnFalse()
        {
            //arrange
            var productId = Guid.NewGuid();
            var containerQR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product();
                });

            containerRepoMock.Setup(x => x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Container, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container();
                });

            productReadServiceMock.Setup(x => x.GetContainerByProductId(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new ContainerDto();
                });

            containerRepoMock.Setup(x => x.GetContainerById(It.IsAny<Guid>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Container()
                    {
                        Products =  new List<ContainerProduct>()
                        {
                            new ContainerProduct()
                            {
                                ProductId = productId
                            }
                        }
                    };
                });

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 0;
            });

            // Act + Assert
            Assert.False(await productWriteService.AddProductToContainer(productId, containerQR));
        }
        #endregion

        #region RemoveProductFromContainer

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void RemoveProductFromContainer_GivenContainerIsNull_ThrowArgumentNullException()
        {
            //arrange
            var productId = Guid.NewGuid();
            Container container = null;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            Action act = () =>  productWriteService.RemoveProductFromContainer(ref container, productId);

            //assert
            Assert.Throws<ArgumentNullException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void RemoveProductFromContainer_ContainerIsNotNullButProductIdIsEmpty_ThrowArgumentException()
        {
            //arrange
            var productId = Guid.Empty;
            var container = new Container();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            Action act = () => productWriteService.RemoveProductFromContainer(ref container, productId);

            //assert
            Assert.Throws<ArgumentException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void RemoveProductFromContainer_ContainerIsNotNullProductIdIsNotEmptyButProductsOfContaierAreNull_ThrowArgumentNullException()
        {
            //arrange
            var productId = Guid.NewGuid();
            var container = new Container();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            Action act = () => productWriteService.RemoveProductFromContainer(ref container, productId);

            //assert
            Assert.Throws<ArgumentNullException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void RemoveProductFromContainer_ContainerIsNotNullProductIdIsNotEmptyAndProductsOfContainerAreNotNullButRemovingFailed_ReturnFalse()
        {
            //arrange
            var productId = Guid.NewGuid();
            var container = new Container(){
                Products = new List<ContainerProduct>()
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            var result = productWriteService.RemoveProductFromContainer(ref container, productId);

            //assert
            Assert.Equal(false, result);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void RemoveProductFromContainer_ContainerIsNotNullProductIdIsNotEmptyAndProductsOfContainerAreNotNullAndRemovingWasSuccessfully_ReturnTrue()
        {
            //arrange
            var testProductId = Guid.NewGuid();
            var container = new Container()
            {
                Products = new List<ContainerProduct>()
                {
                    new ContainerProduct()
                    {
                        ProductId = testProductId
                    }
                }
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            var result = productWriteService.RemoveProductFromContainer(ref container, testProductId);

            //assert
            Assert.Equal(true, result);
        }
        #endregion

        #region RentProductTests

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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
                async () => await productWriteService.RentProduct(testGuid, 1)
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

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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

            productRepoMock.Setup(x => x.RentProduct(It.IsAny<Guid>(), It.IsAny<int>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            // Act + Assert
            Assert.False(await productWriteService.RentProduct(testGuid, 2));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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

            productRepoMock.Setup(x => x.RentProduct(It.IsAny<Guid>(), It.IsAny<int>())).Returns(async () =>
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
            Assert.False(await productWriteService.RentProduct(testGuid, 2));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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

            productRepoMock.Setup(x => x.RentProduct(It.IsAny<Guid>(), It.IsAny<int>())).Returns(async () =>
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
            Assert.True(await productWriteService.RentProduct(testGuid, 2));
        }
        #endregion

        #region UpdateProductAsync
        [Fact]
        public async void UpdateProductAsync_ProductUpdateWasSuccessfullySavedInDatabase_ReturnTrue()
        {
            // Arrange
            var productWithChanges = new ProductEditDto();

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            // Act + Assert
            Assert.True(await productWriteService.UpdateProductAsync(productWithChanges));
        }

        [Fact]
        public async void UpdateProductAsync_ProductUpdateFailedInDatabse_ReturnFalse()
        {
            // Arrange
            var productWithChanges = new ProductEditDto();

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            // Act + Assert
            Assert.True(await productWriteService.UpdateProductAsync(productWithChanges));
        }
        #endregion

        #region RentProductTests

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void ReturnProduct_GivenGuidIsEmpty_ThrowsArgumentException()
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
                async () => await productWriteService.ReturnProduct(testGuid, 0)
            );

            // Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("The Guid cannot be Empty!", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void ReturnProduct_ReturnProductOperatioFromProductRepoWasNotSuccessfull_ReturnFalse()
        {
            // Arrange
            var testGuid = Guid.NewGuid();

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.ReturnProduct(It.IsAny<Guid>(), It.IsAny<int>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            // Act + Assert
            Assert.False(await productWriteService.ReturnProduct(testGuid, 1));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void ReturnProduct_SaveChangesOnDatabaseFailed_ReturnFalse()
        {
            // Arrange
            var testGuid = Guid.NewGuid();

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.ReturnProduct(It.IsAny<Guid>(), It.IsAny<int>())).Returns(async () =>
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
            Assert.False(await productWriteService.ReturnProduct(testGuid, 2));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void ReturnProduct_GuidNotEmptyAndRentProductSuccessfullyAndChangesWereMadeSuccessfullyOnDatabase_ReturnTrue()
        {
            // Arrange
            var testGuid = Guid.NewGuid();

            //mock dependencies for ProductWriteService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();
            var productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.ReturnProduct(It.IsAny<Guid>(), It.IsAny<int>())).Returns(async () =>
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
            Assert.True(await productWriteService.ReturnProduct(testGuid, 2));
        }
        #endregion

        #region DeleteProductAsync

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void DeleteProductAsync_GivenGuidIsEmpty_ThrowsArgumentException()
        {
            var testGuid = Guid.Empty;

            //arrange
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            Func<Task> act = (
               async () => await productWriteService.DeleteProductAsync(testGuid)
            );

            //act & assert
            await Assert.ThrowsAsync<ArgumentException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void DeleteProductAsync_QueriedProductFromRepositoryIsNull_ThrowsArgumentException()
        {
            var testGuid = Guid.NewGuid();

            //arrange
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            //act
            Func<Task> act = (
               async () => await productWriteService.DeleteProductAsync(testGuid)
            );

            //act & assert
            await Assert.ThrowsAsync<ArgumentException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void DeleteProductAsync_GivenProductIdDoesExistAndDeletionIsSuccessfull_ReturnsTrue()
        {
            var testGuid = Guid.NewGuid();

            //arrange
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();
            var productReadServiceMock = new Mock<IProductReadService>();

            IProductWriteService productWriteService = new ProductWriteService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object, productReadServiceMock.Object);

            productRepoMock.Setup(x => x.GetAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new Product();
            });

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            // Act + Assert
            Assert.True(await productWriteService.DeleteProductAsync(testGuid));
        }
        #endregion
    }
}
