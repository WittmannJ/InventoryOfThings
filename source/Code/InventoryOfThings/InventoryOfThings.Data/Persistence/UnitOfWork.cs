using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Data.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Data.Persistence
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private InventoryOfThingsContext context;

        public bool IsContextDisabled => this.context == null;

        public UnitOfWork(InventoryOfThingsContext context)
        {
            this.context = context;

            Products = new ProductRepository(this.context);
            Containers = new ContainerRepository(this.context);
            Transactions = new TransactionRepository(this.context);
        }

        #region Repository for each table
        public IProductRepository Products { get; private set; }

        public IContainerRepository Containers { get; private set; }

        public ITransactionRepository Transactions { get; private set; }
        #endregion

        #region Methods
        /// <summary>
        /// The complete.
        /// </summary>
        /// <exception cref="DbUpdateException">
        /// An error occurred sending updates to the database.
        /// </exception>
        /// <returns>
        ///     The <see cref="int"/>; 1 => save successfully, 0 => save unsuccessful
        /// </returns>
        /// <exception cref="DbUpdateConcurrencyException">
        ///     A database command did not affect the expected numer of rows. This usually indicates an optimistic
        ///     concurrency violation; tht is, a row has been changed in the database since it was queried.
        /// </exception>
        /// <exception cref="DbEntityValidationException">
        ///     The save was aborted because validation of entity property values failed.
        /// </exception>
        /// <exception cref="NotSupportedException">
        ///     An attempt was made to use unsupported behavior such as executing multiple asynchronous commands concurrently 
        ///     on the same context instance.
        /// </exception>
        /// <exception cref="ObjectDisposedException">
        ///     The context or connection have been disposed.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        ///     Some error occured attempting to process entities in the context either before or after sending commands
        ///     to the database
        /// </exception>
        public int Complete() => this.context.SaveChanges();

        public async Task<int> CompleteAsync() => await this.context.SaveChangesAsync();

        /// <summary>
        /// The dispose.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// The dispose.
        /// </summary>
        /// <param name="disposing">True to dispose, false to not dispose.</param>
        private void Dispose(bool disposing)
        {
            if (!disposing)
            {
                return;
            }

            if (this.context == null)
            {
                return;
            }

            this.context.Dispose();
            this.context = null;
        }
        #endregion
    }
}
