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
        /// Query to get all containers from the databse
        /// </summary>
        /// <returns>List of all available containers in the database</returns>
        Task<List<Container>> GetAllContainers();

        /// <summary>
        /// Query to get a specific container from the database
        /// </summary>
        /// <param name="id">Guid of the specific container</param>
        /// <returns>Container object according to the given id</returns>
        Task<Container> GetContainerById(Guid id);

        /// <summary>
        /// Updates the given container object in the database
        /// </summary>
        /// <param name="container">Container object which should be updated in the database</param>
        void UpdateContainer(Container container);

        /// <summary>
        /// Deletes the given container from the database
        /// </summary>
        /// <param name="container">Container object which should be deleted from the database</param>
        void DeleteContainer(Container container);

        /// <summary>
        /// Creates the given container in the database
        /// </summary>
        /// <param name="container">Container object which should be created in the database</param>
        void CreateContainer(Container container);
    }
}
