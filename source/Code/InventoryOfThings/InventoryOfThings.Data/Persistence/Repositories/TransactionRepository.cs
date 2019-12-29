using System;
using System.Collections.Generic;
using System.Text;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(InventoryOfThingsContext context) : base(context)
        {
        }
    }
}
