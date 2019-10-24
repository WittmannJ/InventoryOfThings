using InventoryOfThings.Data.Core.Repositories;
using System;

namespace InventoryOfThings.Data.Core
{
    public interface IUnitOfWork : IDisposable
    {
        #region IRepositories for each table
        IProductRepository Products { get; }

        IContainerRepository Containers { get; }
        #endregion

        bool IsContextDisabled { get; }

        int Complete();
    }
}
