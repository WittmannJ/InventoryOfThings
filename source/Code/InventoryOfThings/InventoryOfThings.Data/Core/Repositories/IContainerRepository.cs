using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Persistence.Repositories;
using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Core.Repositories
{
    public interface IContainerRepository : IRepository<Container>
    {
        /// <summary>
        /// Creates a Container in the database
        /// </summary>
        /// <param name="container">Container object which should be created in the database</param>
        void CreateContainer(Container container);

        /// <summary>
        /// Updates the given container object in the database
        /// </summary>
        /// <param name="container">Container object which should be updated in the database</param>
        void UpdateContainer(ContainerDto container);

        /// <summary>
        /// Deletes the given container from the database
        /// </summary>
        /// <param name="container">Container object which should be deleted from the database</param>
        void DeleteContainer(ContainerDto container);

        void AssignParentOfContainer(ContainerDto childContainer, ContainerDto parentContainer);

        Task<Container> GetContainerById(Guid containerId);

        Task<List<Container>> GetAllContainers();

        Task<bool> CheckExistanceByQR(Guid? QR);

        Task<Container> GetContainerByProductId(Guid productGuid);

        Task<bool> ContainerIsAParentContainer(Guid containerId);

        Task<List<Container>> GetAllContainersWithDependenciesAsync();
    }
}
