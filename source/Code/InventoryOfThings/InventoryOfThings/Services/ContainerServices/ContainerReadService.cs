using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Shared;

namespace InventoryOfThings.Services.ContainerServices
{
    public class ContainerReadService : GenericContainerService, IContainerReadService
    {
        public ContainerReadService(IUnitOfWork uow) : base(uow)
        {
        }

        public async Task<ContainerDto> GetContainerByIdAsync(Guid containerId)
        {
            if (containerId.Equals(Guid.Empty))
            {
                throw new ArgumentException("The containerId cannot be Empty. Please Provide a valid Guid for the containerId");
            }
           
            var containerfromDatabase = await _containerRepository.GetContainerById(containerId);

            if (containerfromDatabase == null)
            {
                return null;
            }

            var container = new ContainerDto
            {
                Id = containerId,
                Name = containerfromDatabase.Name,
                Description = containerfromDatabase.Description,
                QR = containerfromDatabase.QR,
                ShortDescription = containerfromDatabase.ShortDescription,
                ParentQR = containerfromDatabase?.Parent?.QR,
                ParentID = containerfromDatabase.ParentID
            };

            return container;
        }

        public async Task<ContainerDto> GetContainerByQRAsync(Guid qrCode)
        {
            if (qrCode.Equals(Guid.Empty))
            {
                throw new ArgumentException("The qrCode cannot be Empty. Please provide a valid QR code for the container!");
            }
            var container = await _containerRepository.FindOneAsync(b => b.QR.Equals(qrCode));

            if (container != null)
            {
                var containerDto = new ContainerDto
                {
                    Id = container.Id,
                    ParentID = container.ParentID,
                    Name = container.Name,
                    Description = container.Description,
                    QR = container.QR,
                    ShortDescription = container.ShortDescription
                };
                return containerDto;
            }
            return null;
        }

        public async Task<int> GetContainerProductCountAsync(Guid containerId)
        {
            if (containerId.Equals(Guid.Empty))
            {
                throw new ArgumentException("containerID must not be empty!");
            }
            
            var containerFromDb = await _containerRepository.GetContainerById(containerId);
            if (containerFromDb == null)
            {
                throw new Exception("Couldn't retrieve Container from DB. Container was null!");
            }

            if (containerFromDb.Products == null)
            {
                throw new Exception("Product List for container was null!");
            }
            return containerFromDb.Products.Count();
        }

        /// <summary>
        /// Determines if the Container of the given containerId is a parent Container
        /// </summary>
        /// <param name="containerId"></param>
        /// <returns>true, if the container is a parent container otherwise false </returns>
        public async Task<bool> CheckIfContainerIsAParentContainer(Guid containerId)
        {
            return await _containerRepository.ContainerIsAParentContainer(containerId);
        }

        public async Task<List<ContainerDto>> GetContainersAsync()
        {
            List<ContainerDto> containers = new List<ContainerDto>();

            var containersFromDatabase = await _containerRepository.GetAllAsync();

            foreach (var containerFromDatabase in containersFromDatabase)
            {
                //Id, Name, IsWorking, ShortDescription, IsAvailable, Amount
                var containerDtoToAdd = new ContainerDto
                {
                    Id = containerFromDatabase.Id,
                    Name = containerFromDatabase.Name,
                    ShortDescription = containerFromDatabase.ShortDescription,
                    QR = containerFromDatabase.QR,
                    ParentID = containerFromDatabase.ParentID
                };
                containers.Add(containerDtoToAdd);
            }
            return containers;
        }

    }
}
