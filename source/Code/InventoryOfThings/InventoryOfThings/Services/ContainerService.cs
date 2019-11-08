using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;

namespace InventoryOfThings.Services
{
    public class ContainerService : IContainerService
    {

        private readonly IContainerRepository _containerRepository;

        private readonly IUnitOfWork _unitOfWork;

        public ContainerService(IUnitOfWork uow)
        {
            _containerRepository = uow.Containers;
            _unitOfWork = uow;
        }

        public async Task<bool> CreateContainerAsync(ContainerDto containerToCreate)
        {
            var container = new Container
            {
                Id = Guid.NewGuid(),
                Name = containerToCreate.Name,
                Description = containerToCreate.Description,
                QR = containerToCreate.QR,
                ShortDescription = containerToCreate.ShortDescription,
                ParentID = containerToCreate.ParentID
            };

            _containerRepository.CreateContainer(container);
            Console.WriteLine(container.Id.ToString());
            var success = await _unitOfWork.CompleteAsync();

            return success > 0;
        }

        public async Task<bool> UpdateContainerAsync(ContainerDto containerWithChanges)
        {
            _containerRepository.UpdateContainer(containerWithChanges);
            var databaseOperationResult = await _unitOfWork.CompleteAsync();

            return databaseOperationResult > 0;
        }

        public async Task<ContainerDto> GetContainerByIdAsync(Guid containerId)
        {
            var containerfromDatabase = await _containerRepository.GetAsync(containerId);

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
                ShortDescription = containerfromDatabase.ShortDescription
            };

            return container;
        }

        public async Task<List<ContainerDto>> GetContainersAsync()
        {
            List<ContainerDto> containers = new List<ContainerDto>();

            var containersFromDatabase = await _containerRepository.GetAllAsync();

            foreach (Container containerFromDatabase in containersFromDatabase)
            {
                //Id, Name, IsWorking, ShortDescription, IsAvailable, Amount
                var containerDtoToAdd = new ContainerDto
                {
                    Id = containerFromDatabase.Id,
                    Name = containerFromDatabase.Name,
                    ShortDescription = containerFromDatabase.ShortDescription
                };
                containers.Add(containerDtoToAdd);

            }

            return containers;
        }

        public async Task<ContainerDto> GetContainerByQRAsync(Guid qrCode)
        {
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
    }
}
