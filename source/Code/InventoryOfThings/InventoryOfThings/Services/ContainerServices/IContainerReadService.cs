using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GridShared;
using GridShared.Utility;
using InventoryOfThings.Data.Core.Domain;
using Microsoft.Extensions.Primitives;

namespace InventoryOfThings.Services.ContainerServices
{
    public interface IContainerReadService
    {
        Task<ContainerDto> GetContainerByIdAsync(Guid containerId);

        Task<List<ContainerDto>> GetContainersAsync();

        Task<ContainerDto> GetContainerByQRAsync(Guid qrCode);

        Task<int> GetContainerProductCountAsync(Guid containerId);

        Task<bool> CheckIfContainerIsAParentContainer(Guid containerId);

        Task<ItemsDTO<ContainerDto>> GetContainersGridRowsAsync(Action<IGridColumnCollection<ContainerDto>> columns,
            QueryDictionary<StringValues> query);
    }
}
