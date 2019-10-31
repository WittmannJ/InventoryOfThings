using System;
using InventoryOfThings.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryOfThings.Services
{
    public interface IContainerService
    {
        Task<bool> CreateContainerAsync(ContainerDto containerToCreate);

        Task<ContainerDto> GetContainerByIdAsync(Guid containerId);
    }
}
