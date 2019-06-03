using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class ComponentRepository : Repository<Component>, IComponentRepository
    {
        //TODO: Inject InventoryOfThingsContext => IDatabaseContext
        public ComponentRepository(InventoryOfThingsContext context) : base(context)
        {
        }

        //TODO: Add logic for declared functions in IComponentRepository
    }
}
