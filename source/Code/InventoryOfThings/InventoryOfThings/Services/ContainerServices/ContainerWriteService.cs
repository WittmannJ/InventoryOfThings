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
    public class ContainerWriteService : GenericContainerService, IContainerWriteService
    {
        public ContainerWriteService(IUnitOfWork uow) : base(uow)
        {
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
    }
}
