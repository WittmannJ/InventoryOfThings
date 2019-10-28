using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class ContainerRepository : Repository<Container>, IContainerRepository
    {
        public ContainerRepository(InventoryOfThingsContext context) : base(context)
        {
        }

        public void CreateContainer(Container container)
        {
            throw new NotImplementedException();
        }

        public void DeleteContainer(Container container)
        {
            throw new NotImplementedException();
        }

        public Task<List<Container>> GetAllContainers()
        {
            throw new NotImplementedException();
        }

        public Task<Container> GetContainerById(Guid id)
        {
            throw new NotImplementedException();
        }

        public void UpdateContainer(Container container)
        {
            throw new NotImplementedException();
        }
    }
}
