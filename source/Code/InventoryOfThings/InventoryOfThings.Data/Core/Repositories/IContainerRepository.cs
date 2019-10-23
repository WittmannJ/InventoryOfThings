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
    }
}
