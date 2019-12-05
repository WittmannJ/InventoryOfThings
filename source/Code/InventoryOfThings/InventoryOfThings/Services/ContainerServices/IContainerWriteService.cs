using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services.ContainerServices
{
    public interface IContainerWriteService
    {
        Task<bool> CreateContainerAsync(ContainerDto containerToCreate);

        Task<bool> UpdateContainerAsync(ContainerDto containerWithChanges);

        Task<bool> DeleteContainerAsync(Guid containerToDelete);

    }
}
