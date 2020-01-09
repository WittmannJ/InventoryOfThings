using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GridMvc.Server;
using GridShared;
using GridShared.Utility;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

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
                ParentID = containerfromDatabase?.ParentID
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

            var containersFromDatabase = await _containerRepository.GetAllContainersWithDependenciesAsync();

            try
            {
                foreach (var containerFromDatabase in containersFromDatabase)
                {
                    //Id, Name, IsWorking, ShortDescription, IsAvailable, Amount
                    var containerDtoToAdd = new ContainerDto
                    {
                        Id = containerFromDatabase.Id,
                        Name = containerFromDatabase?.Name,
                        ShortDescription = containerFromDatabase?.ShortDescription,
                        Description = containerFromDatabase?.Description,
                        QR = containerFromDatabase?.QR,
                        ParentID = containerFromDatabase?.ParentID,
                        ParentQR = containerFromDatabase?.Parent?.QR,
                        ParentName = containerFromDatabase?.Parent?.Name
                    };
                    containers.Add(containerDtoToAdd);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            
            return containers;
        }

        /// <summary>
        /// Creates a GridServer for ContainerDtos with specific configurations and returns the item to display.
        /// </summary>
        /// <param name="columns"> Specific columns which should be displayed </param>
        /// <param name="query"> Specific query</param>
        /// <returns> List of ContainerDtos which should be displayed </returns>
        public async Task<ItemsDTO<ContainerDto>> GetContainersGridRowsAsync(Action<IGridColumnCollection<ContainerDto>> columns,
            QueryDictionary<StringValues> query)
        {
            var server = new GridServer<ContainerDto>(await GetContainersAsync(), new QueryCollection(query),
                    true, "containersGrid", columns, 10)
                .Sortable()
                .Filterable()
                .SetStriped(true)
                .WithMultipleFilters()
                .WithGridItemsCount()
                .Searchable(true, false)
                .ChangePageSize(true);

            // return items to displays
            return server.ItemsToDisplay;
        }
    }
}
