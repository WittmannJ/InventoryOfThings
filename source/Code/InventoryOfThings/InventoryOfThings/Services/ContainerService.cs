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

        public async Task<ContainerDto> GetContainerByIdAsync(Guid containerId)
        {
            var containerfromDatabase = await _containerRepository.GetAsync(containerId);

            if (containerfromDatabase == null)
            {
                return null;
            }

            var container = new ContainerDto
            {
                Id = Guid.NewGuid(),
                Name = containerfromDatabase.Name,
                Description = containerfromDatabase.Description,
                QR = containerfromDatabase.QR,
                ShortDescription = containerfromDatabase.ShortDescription
            };

            return container;
        }
    }
}
