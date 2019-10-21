using InventoryOfThings.Data.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Core
{
    public interface IUnitOfWork : IDisposable
    {
        #region IRepositories for each table
        //IComponentRepository Components { get; }
        IProductRepository Products { get; }

        IContainerRepository Containers { get; }
        #endregion

        bool IsContextDisabled { get; }

        int Complete();
    }
}
