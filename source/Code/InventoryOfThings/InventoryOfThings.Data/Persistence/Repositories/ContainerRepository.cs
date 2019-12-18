using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Internal;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class ContainerRepository : Repository<Container>, IContainerRepository
    {
        public ContainerRepository(InventoryOfThingsContext context) : base(context)
        {
        }

        public void CreateContainer(Container container)
        {
            this.Context.AddAsync(container);
        }

        public void AssignParentOfContainer(ContainerDto childContainer, ContainerDto parentContainer)
        {
            Container container = GetAsync(childContainer.Id).Result;

            container.ParentID = parentContainer.Id;

            Context.Update(container);
        }

        //TODO: Definieren welche Delete-Operationen ausgeführt werden müssen, bevor der Container gelöscht werden kann (FK-Beziehungen)
        public void DeleteContainer(ContainerDto container)
        {
            throw new NotImplementedException();
        }

        public async void UpdateContainer(ContainerDto containerWithChanges)
        {
            // Get product from db
            Container container = await GetAsync(containerWithChanges.Id);

            // Modify container
            container.Name = containerWithChanges.Name;
            container.Description = containerWithChanges.Description;
            container.ShortDescription = containerWithChanges.ShortDescription;
            container.QR = containerWithChanges.QR;
            container.ParentID = containerWithChanges.ParentID;

            // Update-Function 
            Context.Update(container);
        }

        public async Task<Container> GetContainerById(Guid containerId)
        {
            return await this.Context.Containers
                .Include(r => r.Products)
                .Include(r => r.Parent)
                .FirstOrDefaultAsync(b => b.Id.Equals(containerId));
        }

        public async Task<List<Container>> GetAllContainers()
        {
            return await this.Context.Containers.Include(r => r.Products).ToListAsync(); ;
        }

        public async Task<bool> CheckExistanceByQR(Guid? QR)
        {
            return await this.Context.Containers.AnyAsync(o => o.QR.Equals(QR));
        }

        /// <summary>
        /// Queries the container by given productGuid and loads all dependencies (Products, Parents)
        /// </summary>
        /// <param name="productGuid"> product guid for which the container is needed </param>
        /// <returns> the specific container object </returns>
        public async Task<Container> GetContainerByProductId(Guid productGuid)
        {
            return await this.Context.Containers
                .Include(r => r.Products)
                .Include(r => r.Parent)
                .FirstOrDefaultAsync(b => b.Products.Any(c => c.ProductId.Equals(productGuid)));
        }

        public async Task<bool> ContainerIsAParentContainer(Guid containerId)
        {
            return await this.Context.Containers
                .Include(r => r.Parent)
                .AnyAsync(r => r.ParentID == containerId);

        }

        public async Task<List<Container>> GetAllContainersWithDependenciesAsync()
        {
            return await this.Context.Containers
                .Include(r => r.Products)
                .Include(r => r.Parent)
                .ToListAsync();
        }
    }
}
