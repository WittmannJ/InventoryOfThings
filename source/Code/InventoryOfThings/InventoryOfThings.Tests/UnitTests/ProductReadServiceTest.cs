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

        /// <summary>
        /// Test aus Entwickler-Perspektive
        /// </summary>
        [Fact]
        public async void getCountOfProducts_ProductCountSuccessfullyReturned_ReturnTrue()
        {
            //mock dependencies for ProductReadService
            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            var productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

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

        #region GetContainerByProductId

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByProductId_GivenProductIdIsEmpty_ThrowArgumentException()
        {
            //arrange
            var productId = Guid.Empty;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            //act
            Func<Task> act = (
                async () => await productReadService.GetContainerByProductId(productId)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("Product id cannot be empty!", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void
            GetContainerByProductId_GivenProductIsNotEmptyButQueryForAllContainersIsNull_ThrowArgumentException()
        {
            //arrange
            var productId = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            containerRepoMock.Setup(x => x.GetAllContainers())
                .Returns(async () =>
                {
                    await Task.Yield();
                    return null;
                });

            //act
            Func<Task> act = (
                async () => await productReadService.GetContainerByProductId(productId)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("No containers available in the database", exception.Message);
        }

        /// <summary>
        /// Test aus Enticklerperspektive
        /// </summary>
        [Fact]
        public async void
            GetContainerByProductId_GivenProductIsNotEmptyButQueryForAllContainersIsEmpty_ThrowArgumentException()
        {
            //arrange
            var productId = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            containerRepoMock.Setup(x => x.GetAllContainers())
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new List<Container>();
                });

            //act
            Func<Task> act = (
                async () => await productReadService.GetContainerByProductId(productId)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("No containers available in the database", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByProductId_NoSpecificContainerWasFound_ReturnNull()
        {
            //arrange
            var productId = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            containerRepoMock.Setup(x => x.GetAllContainers())
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new List<Container>()
                    {
                        new Container(),
                        new Container()
                    };
                });

            //act
            var result = await productReadService.GetContainerByProductId(productId);

            //assert
            Assert.Null(result);
        }

        /// <summary>
        /// Test aus Enticklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByProductId_ContainerForProductWasFound_ReturnContainerObject()
        {
            //arrange
            var productId = Guid.NewGuid();
            var destinationContainer = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            containerRepoMock.Setup(x => x.GetAllContainers())
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new List<Container>()
                    {
                        new Container()
                        {
                            Products = new List<ContainerProduct>()
                            {
                                new ContainerProduct()
                                {
                                    ProductId = productId,
                                    ContainerId = destinationContainer
                                },
                                new ContainerProduct()
                                {
                                    ProductId = Guid.NewGuid(),
                                    ContainerId = Guid.NewGuid()
                                }

                            },
                            Description = "This one is the right container",
                            Id = destinationContainer,
                            ShortDescription = "Short Description",
                            QR = Guid.NewGuid(),
                            Name = "TestContainerName",
                            ParentID = Guid.NewGuid(),


                        },
                        new Container()
                        {
                            Products = new List<ContainerProduct>()
                            {
                                new ContainerProduct()
                                {
                                    ProductId = Guid.NewGuid(),
                                    ContainerId = Guid.NewGuid()
                                },
                                new ContainerProduct()
                                {
                                    ProductId = Guid.NewGuid(),
                                    ContainerId = Guid.NewGuid()
                                }

                            }
                        },
                    };
                });

            //act
            var result = await productReadService.GetContainerByProductId(productId);

            //assert
            Assert.NotNull(result);
            Assert.Equal("This one is the right container", result.Description);
        }

        #endregion

        #region CheckIfQRCodeIsAlreadyAssignedToAContainer

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAContainer_GivenContainerQRIsNull_ReturnFalse()
        {
            //arrange
            Guid? productId = null;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(productId));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAContainer_GivenContainerQRIsEmpty_ReturnFalse()
        {
            //arrange
            var productId = Guid.Empty;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(productId));
        }

        /// <summary>
        /// Test aus Enwicklerperspektive
        /// </summary>
        [Fact]
        public async void
            CheckIfQRCodeIsAlreadyAssignedToAContainer_GivenContainerQRIsNotNullOrEmptyAndQRCodeIsAlreadyAssigned_ReturnTrue()
        {
            //arrange
            var productId = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            containerRepoMock.Setup(x => x.CheckExistanceByQR(It.IsAny<Guid?>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return true;
                });

            //act + assert
            Assert.True(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(productId));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void
            CheckIfQRCodeIsAlreadyAssignedToAContainer_GivenContainerQRIsNotNullOrEmptyAndQRCodeIsNotAssigned_ReturnFalse()
        {
            //arrange
            var productId = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            containerRepoMock.Setup(x => x.CheckExistanceByQR(It.IsAny<Guid?>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return false;
                });

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(productId));
        }

        #endregion

        #region GetProductByQRAsync

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetProductByQRAsync_GivenQRCodeIsEmpty_ThrowArgumentException()
        {
            //arrange
            var qrCode = Guid.Empty;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);


            //act
            Func<Task> act = (
                async () => await productReadService.GetProductByQRAsync(qrCode)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Equal("QR code cannot be empty!", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetProductByQRAsync_GivenQRCodeIsNotEmptyButQueriedProductIsNull_ReturnNull()
        {
            //arrange
            var qrCode = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x =>
                    x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return null;
                });

            //act
            var result = await productReadService.GetProductByQRAsync(qrCode);

            //assert
            Assert.Null(result);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetProductByQRAsync_GivenQRCodeIsNotEmptyAndQueriedProductIsNotNull_ReturnProductDtoObject()
        {
            //arrange
            var qrCode = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x =>
                    x.FindOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .Returns(async () =>
                {
                    await Task.Yield();
                    return new Product()
                    {
                        Description = "The right one!"
                    };
                });

            //act
            var result = await productReadService.GetProductByQRAsync(qrCode);

            //assert
            Assert.NotNull(result);
            Assert.IsType<ProductDto>(result);
            Assert.Equal("The right one!", result.Description);
        }
        #endregion

        #region CheckIfQRCodeIsAlreadyAssignedToAProduct

        #region WithGuid

        /// <summary>
        /// Test aus Enticklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAProduct_GivenQRCodeIsEmpty_ReturnFalse()
        {
            //arrange
            var qrCode = Guid.Empty;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(qrCode));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAProduct_GivenQRCodeIsNotEmptyButNoCorrespondingProductForQRAvailable_ReturnFalse()
        {
            //arrange
            var qrCode = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x => x.CheckExistanceByQR(It.IsAny<Guid?>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(qrCode));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAProduct_GivenQRCodeIsNotEmptyAndCorrespondingProductIsAvailable_ReturnTrue()
        {
            //arrange
            var qrCode = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x => x.CheckExistanceByQR(It.IsAny<Guid?>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            //act + assert
            Assert.True(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(qrCode));
        }
        #endregion

        
        #region WithProductDtoObject

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAProduct_GivenProductDtoIsNull_ThrowArgumentNullException()
        {
            //arrange
            ProductDto productDto = null;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);


            //act
            Func<Task> act = (
                async () => await productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(productDto)
            );

            //assert
            await Assert.ThrowsAsync<ArgumentNullException>(act);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAProduct_GivenProductDtoIsNotNullButQRCodeIsNull_ReturnFalse()
        {
            //arrange
            ProductDto productDto = new ProductDto()
            {
                QR = null
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(productDto));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAProduct_GivenQRCodeOfProductDtoIsEmpty_ReturnFalse()
        {
            //arrange
            var productDto = new ProductDto()
            {
                QR = Guid.Empty
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(productDto));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAProduct_GivenProductDtoisNotNullAndProductQrCodeIsNotEmptyAndCorrespondingProductOfQRIsAvailable_ReturnTrue()
        {
            //arrange
            ProductDto productDto = new ProductDto()
            {
                QR = Guid.NewGuid()
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x => x.CheckExistanceByQR(It.IsAny<Guid?>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            //act + assert
            Assert.True(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(productDto));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsAlreadyAssignedToAProduct_GivenProductDtoIsNotNullAndProductQrCodeIsNotEmptyAndCorrespondingProductOfQRIsNotAvailable_ReturnFalse()
        {
            //arrange
            ProductDto productDto = new ProductDto()
            {
                QR = Guid.NewGuid()
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            productRepoMock.Setup(x => x.CheckExistanceByQR(It.IsAny<Guid?>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(productDto));
        }
        #endregion

        #endregion

        #region GetProductsAsync

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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

        #region GetProductByIdAsync

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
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

        #region CheckIfQRCodeIsNotAlreadyAssignedToAContainer

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsNotAlreadyAssignedToAContainer_GivenQRCodeIsNull_ReturnFalse()
        {
            //arrange
            Guid? qrCode = null;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(qrCode));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsNotAlreadyAssignedToAContainer_GivenQRCodeIsEmpty_ReturnFalse()
        {
            //arrange
            var qrCode = Guid.Empty;

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);
            
            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(qrCode));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsNotAlreadyAssignedToAContainer_GivenQRCodeIsNotNullAndNotEmptyAndIsAlreadyAssigned_ReturnFalse()
        {
            //arrange
            var qrCode = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            containerRepoMock.Setup(x => x.CheckExistanceByQR(It.IsAny<Guid?>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            //act + assert
            Assert.False(await productReadService.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(qrCode));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void CheckIfQRCodeIsNotAlreadyAssignedToAContainer_GivenQRCodeIsNotNullAndNotEmptyAndIsNotAlreadyAssigned_ReturnTrue()
        {
            //arrange
            var qrCode = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            var containerRepoMock = new Mock<IContainerRepository>();
            var productRepoMock = new Mock<IProductRepository>();

            IProductReadService productReadService =
                new ProductReadService(uowMock.Object, containerRepoMock.Object, productRepoMock.Object);

            containerRepoMock.Setup(x => x.CheckExistanceByQR(It.IsAny<Guid?>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            //act + assert
            Assert.True(await productReadService.CheckIfQRCodeIsNotAlreadyAssignedToAContainer(qrCode));
        }
        #endregion
    }
}
