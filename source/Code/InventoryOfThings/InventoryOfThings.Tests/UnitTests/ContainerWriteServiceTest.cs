using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Services.ContainerServices;
using InventoryOfThings.Services.ProductServices;
using InventoryOfThings.Shared;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace InventoryOfThings.Tests.UnitTests
{
    public class ContainerWriteServiceTest
    {
        #region CreateContainerAsync
        [Fact]
        public async void CreateContainerAsync_GivenNullValue_ThrowsArgumentNullException()
        {
            //arrange
            ContainerDto containerToCreate = null;
            var uowMock = new Mock<IUnitOfWork>().Object;
            var containerReadServiceMock = new Mock<IContainerReadService>().Object;
            var productReadServiceMock = new Mock<IProductReadService>().Object;
            var containerWriteService = new ContainerWriteService(uowMock, containerReadServiceMock, productReadServiceMock);

            //act
            Func<Task> act = (
                async () => await containerWriteService.CreateContainerAsync(containerToCreate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentNullException>(act);
            Assert.Contains("containerToCreate cannot be null! Please supply a valid ContainerDto-Instance!", exception.Message);
        }

        [Fact]
        public async void CreateContainerAsync_GivenEmptyGuid_ThrowsArgumentException()
        {
            //arrange
            ContainerDto containerToCreate = new ContainerDto();
            containerToCreate.QR = Guid.Empty;            

            var uowMock = new Mock<IUnitOfWork>().Object;
            var containerReadServiceMock = new Mock<IContainerReadService>().Object;
            var productReadServiceMock = new Mock<IProductReadService>().Object;
            var containerWriteService = new ContainerWriteService(uowMock, containerReadServiceMock, productReadServiceMock);

            //act
            Func<Task> act = (
                async () => await containerWriteService.CreateContainerAsync(containerToCreate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("The QR-Value for this container cannot be Empty!", exception.Message);
        }

        [Fact]
        public async void CreateContainerAsync_GivenQRIsAlreadyBeingUsedByAnotherContainer_ThrowsArgumentException()
        {
            //arrange
            ContainerDto containerToCreate = new ContainerDto();
            containerToCreate.QR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>().Object;
            var containerReadServiceMock = new Mock<IContainerReadService>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            //Mock Methods and their return values
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });


            var containerWriteService = new ContainerWriteService(uowMock, containerReadServiceMock, productReadServiceMock.Object);

            //act
            Func<Task> act = (
                async () => await containerWriteService.CreateContainerAsync(containerToCreate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("The QR-Value for this container is already being used by another container! Please choose another Guid for the QR-property", exception.Message);
        }

        [Fact]
        public async void CreateContainerAsync_GivenQRIsAlreadyBeingUsedByAnotherProduct_ThrowsArgumentException()
        {
            //arrange
            ContainerDto containerToCreate = new ContainerDto();
            containerToCreate.QR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>().Object;
            var containerReadServiceMock = new Mock<IContainerReadService>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            //Mock Methods and their return values
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });


            var containerWriteService = new ContainerWriteService(uowMock, containerReadServiceMock, productReadServiceMock.Object);

            //act
            Func<Task> act = (
                async () => await containerWriteService.CreateContainerAsync(containerToCreate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("The QR-Value for this container is already being used by another product! Please choose another Guid for the QR-property", exception.Message);
        }

        [Fact]
        public async void CreateContainerAsync_NewContainerWasSuccessfullyAddedToTheDatabase_ReturnsTrue()
        {
            //arrange
            ContainerDto containerToCreate = new ContainerDto();
            containerToCreate.QR = Guid.NewGuid();

            var uowMock = new Mock<IUnitOfWork>();
            
            
            var containerReadServiceMock = new Mock<IContainerReadService>().Object;
            var productReadServiceMock = new Mock<IProductReadService>();

            //Mock Methods and their return values
            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            uowMock.Setup(x => x.Containers.CreateContainer(It.IsAny<Container>()));
                       
            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadServiceMock, productReadServiceMock.Object);

            //act & assert
            Assert.True(await containerWriteService.CreateContainerAsync(containerToCreate));
        }
        #endregion

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void UpdateContainerAsync_GivenNullValue_ThrowsArgumentNullException()
        {
            //arrange
            ContainerDto containerToUpdate = null;

            var uowMock = new Mock<IUnitOfWork>().Object;
            var containerReadServiceMock = new Mock<IContainerReadService>().Object;
            var productReadServiceMock = new Mock<IProductReadService>().Object;                      
            var containerWriteService = new ContainerWriteService(uowMock, containerReadServiceMock, productReadServiceMock);

            //act
            Func<Task> act = (
                async () => await containerWriteService.UpdateContainerAsync(containerToUpdate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentNullException>(act);
            Assert.Contains("You must supply a valid ContainerDto-instance in order to update a container in the database", exception.Message);
        }

        /// <summary>
        /// Test aus Userperspektive
        /// </summary>
        [Fact]
        public async void UpdateContainerAsync_GivenEmptyValuesForIdAndQR_ThrowsArgumentException()
        {
            //arrange
            ContainerDto containerToUpdate = new ContainerDto
            {
                Id = Guid.Empty,
                QR = Guid.Empty
            };

            var uowMock = new Mock<IUnitOfWork>().Object;
            var containerReadServiceMock = new Mock<IContainerReadService>().Object;
            var productReadServiceMock = new Mock<IProductReadService>().Object;
            var containerWriteService = new ContainerWriteService(uowMock, containerReadServiceMock, productReadServiceMock);

            //act
            Func<Task> act = (
                async () => await containerWriteService.UpdateContainerAsync(containerToUpdate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("The provided instance of ContainerDto needs to have non-empty values for the Id and QR-properties. The Guid-Value mustn't be Guid.Empty!", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void UpdateContainerAsync_ContainerToUpdateCouldNotBeFoundInTheDatabase_ThrowsArgumentNullException()
        {
            //arrange
            ContainerDto containerToUpdate = new ContainerDto
            {
                Id = Guid.NewGuid(),
                QR = Guid.NewGuid()
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerReadServiceMock = new Mock<IContainerReadService>();
            var productReadServiceMock = new Mock<IProductReadService>();


            containerReadServiceMock.Setup(x => x.GetContainerByIdAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return null;
            });

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadServiceMock.Object, productReadServiceMock.Object);

            //act
            Func<Task> act = (
                async () => await containerWriteService.UpdateContainerAsync(containerToUpdate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentNullException>(act);
            Assert.Contains("The container scheduled for updating could not be retrieved from the database!", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void UpdateContainerAsync_UpdatedValueForQRCodeIsAlreadyInUseForAContainer_ThrowsArgumentException()
        {
            //arrange
            ContainerDto containerToUpdate = new ContainerDto
            {
                Id = Guid.NewGuid(),
                QR = Guid.NewGuid()
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerReadServiceMock = new Mock<IContainerReadService>();
            var productReadServiceMock = new Mock<IProductReadService>();


            containerReadServiceMock.Setup(x => x.GetContainerByIdAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new ContainerDto {
                    Id = Guid.NewGuid(),
                    QR = Guid.NewGuid()
                };
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadServiceMock.Object, productReadServiceMock.Object);

            //act
            Func<Task> act = (
                async () => await containerWriteService.UpdateContainerAsync(containerToUpdate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("The QR-Value for this container is already assigned to another container! Please choose another Guid for the QR-property", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void UpdateContainerAsync_UpdatedValueForQRCodeIsAlreadyInUseForAProduct_ThrowsArgumentException()
        {
            //arrange
            ContainerDto containerToUpdate = new ContainerDto
            {
                Id = Guid.NewGuid(),
                QR = Guid.NewGuid()
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerReadServiceMock = new Mock<IContainerReadService>();
            var productReadServiceMock = new Mock<IProductReadService>();


            containerReadServiceMock.Setup(x => x.GetContainerByIdAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new ContainerDto
                {
                    Id = Guid.NewGuid(),
                    QR = Guid.NewGuid()
                };
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return true;
            });

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadServiceMock.Object, productReadServiceMock.Object);

            //act
            Func<Task> act = (
                async () => await containerWriteService.UpdateContainerAsync(containerToUpdate)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("The QR-Value for this container is already assigned to a product! Please choose another Guid for the QR-property", exception.Message);
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void UpdateContainerAsync_UpdatedValueForQRCodeIsNotAlreadyInUseForAProductSoContainerGetsUpdated_ReturnsTrue()
        {
            //arrange
            ContainerDto containerToUpdate = new ContainerDto
            {
                Id = Guid.NewGuid(),
                QR = Guid.NewGuid()
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerReadServiceMock = new Mock<IContainerReadService>();
            var productReadServiceMock = new Mock<IProductReadService>();


            containerReadServiceMock.Setup(x => x.GetContainerByIdAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new ContainerDto
                {
                    Id = Guid.NewGuid(),
                    QR = Guid.NewGuid()
                };
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAContainer(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            productReadServiceMock.Setup(x => x.CheckIfQRCodeIsAlreadyAssignedToAProduct(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return false;
            });

            uowMock.Setup(x => x.Containers.UpdateContainer(It.IsAny<ContainerDto>()));
            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
             {
                 await Task.Yield();
                 return 1;
             });

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadServiceMock.Object, productReadServiceMock.Object);            

            //act & assert
            Assert.True(await containerWriteService.UpdateContainerAsync(containerToUpdate));
        }

        /// <summary>
        /// Test aus Entwicklerperspektive
        /// </summary>
        [Fact]
        public async void UpdateContainerAsync_NonUpdatedValueForQRCodeSoContainerGetsUpdated_ReturnsTrue()
        {
            //arrange
            ContainerDto containerToUpdate = new ContainerDto
            {
                Id = Guid.NewGuid(),
                QR = Guid.NewGuid()
            };

            var uowMock = new Mock<IUnitOfWork>();
            var containerReadServiceMock = new Mock<IContainerReadService>();
            var productReadServiceMock = new Mock<IProductReadService>();


            containerReadServiceMock.Setup(x => x.GetContainerByIdAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return containerToUpdate;
            });                        

            uowMock.Setup(x => x.Containers.UpdateContainer(It.IsAny<ContainerDto>()));
            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadServiceMock.Object, productReadServiceMock.Object);

            //act & assert
            Assert.True(await containerWriteService.UpdateContainerAsync(containerToUpdate));
        }

        [Fact]
        public async void DeleteContainerAsync_GivenEmptyGuid_ThrowsArgumentException()
        {
            // arrange
            var uowMock = new Mock<IUnitOfWork>();
            var containerReadService = new Mock<IContainerReadService>();
            var productReadService = new Mock<IProductReadService>();

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadService.Object, productReadService.Object);

            // act            
            Func<Task> act = (
                async () => await containerWriteService.DeleteContainerAsync(Guid.Empty)
            );

            //assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(act);
            Assert.Contains("You must submit a Container GUID that is not empty in order to delete a container in the database", exception.Message);            
        }

        [Fact]
        public async void DeleteContainerAsync_GivenGuidIsNotAssociatedWithAContainerInTheDatabase_ThrowsException()
        {
            // arrange
            var uowMock = new Mock<IUnitOfWork>();
            var containerReadService = new Mock<IContainerReadService>();
            var productReadService = new Mock<IProductReadService>();

            containerReadService.Setup(x => x.GetContainerByIdAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return null;
            });

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadService.Object, productReadService.Object);
            
            // act            
            Func<Task> act = (
                async () => await containerWriteService.DeleteContainerAsync(Guid.NewGuid())
            );

            //assert
            var exception = await Assert.ThrowsAsync<Exception>(act);
            Assert.Contains("Couldn't retrieve the Container for the given GUID. No Existence!", exception.Message);
        }

        [Fact]
        public async void DeleteContainerAsync_GivenGuidIsAssociatedWithAContainerThatStillContainsOneProduct_ThrowsException()
        {
            // arrange
            var uowMock = new Mock<IUnitOfWork>();
            var containerReadService = new Mock<IContainerReadService>();
            var productReadService = new Mock<IProductReadService>();

            containerReadService.Setup(x => x.GetContainerByIdAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new ContainerDto();
            });

            containerReadService.Setup(x => x.GetContainerProductCountAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadService.Object, productReadService.Object);

            // act            
            Func<Task> act = (
                async () => await containerWriteService.DeleteContainerAsync(Guid.NewGuid())
            );

            //assert
            var exception = await Assert.ThrowsAsync<Exception>(act);
            Assert.Contains("You can't delete this Container because it still contains Products", exception.Message);
        }

        [Fact]
        public async void DeleteContainerAsync_GivenGuidIsAssociatedWithAContainerThatDoesNotContainProducts_ReturnsTrue()
        {
            // arrange
            var uowMock = new Mock<IUnitOfWork>();
            var containerReadService = new Mock<IContainerReadService>();
            var productReadService = new Mock<IProductReadService>();

            containerReadService.Setup(x => x.GetContainerByIdAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new ContainerDto();
            });

            containerReadService.Setup(x => x.GetContainerProductCountAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return 0;
            });

            uowMock.Setup(x => x.Containers.GetAsync(It.IsAny<Guid>())).Returns(async () =>
            {
                await Task.Yield();
                return new Container();
            });

            uowMock.Setup(x => x.Containers.Remove(It.IsAny<Container>()));

            uowMock.Setup(x => x.CompleteAsync()).Returns(async () =>
            {
                await Task.Yield();
                return 1;
            });

            var containerWriteService = new ContainerWriteService(uowMock.Object, containerReadService.Object, productReadService.Object);

            // act & assert
            Assert.True(await containerWriteService.DeleteContainerAsync(Guid.NewGuid()));
        }


    }
}
