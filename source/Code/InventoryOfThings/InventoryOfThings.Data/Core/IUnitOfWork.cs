using InventoryOfThings.Data.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Core
{
    public interface IUnitOfWork : IDisposable
    {
        #region Properties
        IComponentRepository Components { get; }
        #endregion

        bool IsContextDisabled { get; }

        int Complete();
    }
}
