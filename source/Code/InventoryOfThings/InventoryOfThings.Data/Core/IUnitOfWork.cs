using InventoryOfThings.Data.Core.Repositories;
using System;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Core
{
    public interface IUnitOfWork : IDisposable
    {
        #region IRepositories for each table
        IProductRepository Products { get; }

        IContainerRepository Containers { get; }

        ITransactionRepository Transactions { get; }
        #endregion

        bool IsContextDisabled { get; }

        int Complete();

        Task<int> CompleteAsync();
    }
}
