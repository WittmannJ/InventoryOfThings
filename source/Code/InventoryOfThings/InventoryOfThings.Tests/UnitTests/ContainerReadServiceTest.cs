using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Services.ContainerServices;
using InventoryOfThings.Shared;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace InventoryOfThings.Tests.UnitTests
{
    public class ContainerReadServiceTest
    {
        #region GetContainerByIdAsync

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByIdAsync_GivenContainerIdIsEmpty_ThrowsArgumentNullException()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();
            var containerReadService = new ContainerReadService(uowMock.Object);

            //act
            Func<Task> act = (
                async () => await containerReadService.GetContainerByIdAsync(Guid.Empty)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("The containerId cannot be Empty. Please Provide a valid Guid for the containerId", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByIdAsync_GivenContainerIdDoesNotExist_ReturnsNull()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.Containers.GetAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return null;
            });

            var containerReadService = new ContainerReadService(uowMock.Object);
            var containerId = Guid.NewGuid();

            //act
            var container = await containerReadService.GetContainerByIdAsync(containerId);

            //act assert
            Assert.Null(container);            
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByIdAsync_GivenContainerIdDoesExist_ReturnsContainerDtoInstance()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.Containers.GetContainerById(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new Container();
            });

            var containerReadService = new ContainerReadService(uowMock.Object);
            var containerId = Guid.NewGuid();

            //act
            var container = await containerReadService.GetContainerByIdAsync(containerId);

            //act assert
            Assert.IsType<ContainerDto>(container);
        }
        #endregion

        #region GetContainerByQRAsync

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByQRAsync_GivenQRCodeIsAnEmptyGuid_throwsArgumentException()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();          
            var containerReadService = new ContainerReadService(uowMock.Object);            

            //act
            Func<Task> act = (
                async () => await containerReadService.GetContainerByQRAsync(Guid.Empty)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("The qrCode cannot be Empty. Please provide a valid QR code for the container!", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByQRAsync_GivenQRCodeDoesNotExist_returnsNull()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.Containers.FindOneAsync(It.IsAny<Expression<Func<Container, bool>>>())).Returns(async () =>
            {
                await Task.Yield();
                return null;
            });

            var containerReadService = new ContainerReadService(uowMock.Object);
            var qrCode = Guid.NewGuid();

            //act & assert
            Assert.Null(await containerReadService.GetContainerByQRAsync(qrCode));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainerByQRAsync_GivenQRCodeDoesExist_returnsContainerDtoInstance()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();



            uowMock.Setup(x => x.Containers.FindOneAsync(It.IsAny<Expression<Func<Container, bool>>>())).Returns(async () =>
            {
                await Task.Yield();
                return new Container();
            });

            var containerReadService = new ContainerReadService(uowMock.Object);
            var qrCode = Guid.NewGuid();

            //act
            var container = await containerReadService.GetContainerByQRAsync(qrCode);

            //assert
            Assert.IsType<ContainerDto>(container);
        }
        #endregion

        #region GetContainersAsync

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainersAsync_ThereAreNoContainersInTheDatabase_returnsEmptyListOfContainerDtos()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.Containers.GetAllAsync()).Returns(async () =>
            {
                await Task.Yield();
                return new List<Container>();                
            });

            var containerReadService = new ContainerReadService(uowMock.Object);

            //act
            var countOfElements = (await containerReadService.GetContainersAsync()).Count;            

            //assert
            Assert.Equal(0, countOfElements);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void GetContainersAsync_ThereIsOneContainerInTheDatabase_returnsListOfContainerDtosWithOneElement()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.Containers.GetAllContainersWithDependenciesAsync()).Returns(async () =>
            {
                await Task.Yield();
                var listOfContainers = new List<Container>();
                listOfContainers.Add(new Container());
                return listOfContainers;
            });

            var containerReadService = new ContainerReadService(uowMock.Object);

            //act
            var countOfElements = (await containerReadService.GetContainersAsync()).Count;

            //assert
            Assert.Equal(1, countOfElements);
        }
        #endregion

        [Fact]
        public async void GetContainerProductCountAsync_GivenEmptyGuid_throwsArgumentException()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            var containerReadService = new ContainerReadService(uowMock.Object);

            // act            
            Func<Task> act = (
                async () => await containerReadService.GetContainerProductCountAsync(Guid.Empty)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("containerID must not be empty!", exception.Message);
        }

        [Fact]
        public async void GetContainerProductCountAsync_GivenGuidIsNotAssociatedWithAContainer_throwsArgumentException()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.Containers.GetContainerById(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return null;
            });

            var containerReadService = new ContainerReadService(uowMock.Object);

            // act            
            Func<Task> act = (
                async () => await containerReadService.GetContainerProductCountAsync(Guid.NewGuid())
            );

            //assert
            var exception = await Assert.ThrowsAsync<Exception>(act);
            Assert.Contains("Couldn't retrieve Container from DB. Container was null!", exception.Message);
        }

        [Fact]
        public async void GetContainerProductCountAsync_GivenGuidIsAssociatedWithAContainerButTheContainerHasANullValueInsteadOfAListOfProducts_throwsArgumentException()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.Containers.GetContainerById(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new Container
                {
                    Products = null
                };
            });

            var containerReadService = new ContainerReadService(uowMock.Object);

            // act            
            Func<Task> act = (
                async () => await containerReadService.GetContainerProductCountAsync(Guid.NewGuid())
            );

            //assert
            var exception = await Assert.ThrowsAsync<Exception>(act);
            Assert.Contains("Product List for container was null!", exception.Message);
        }

        [Fact]
        public async void GetContainerProductCountAsync_GivenGuidIsAssociatedWithAContainerAndContainerContainsOneProduct_returnsOne()
        {
            //arrange
            var uowMock = new Mock<IUnitOfWork>();

            uowMock.Setup(x => x.Containers.GetContainerById(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                List<ContainerProduct> productList = new List<ContainerProduct>();
                productList.Add(new ContainerProduct());
                return new Container
                {
                    Products = productList
                };
            });

            var containerReadService = new ContainerReadService(uowMock.Object);

            //act
            var countOfProducts = (await containerReadService.GetContainerProductCountAsync(Guid.NewGuid()));

            //assert
            Assert.Equal(1, countOfProducts);
        }

    }
}
