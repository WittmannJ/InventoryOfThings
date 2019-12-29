using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;

namespace InventoryOfThings.Services.TransactionService
{
    public class TransactionReadService : GenericTransactionService, ITransactionReadService
    {
        public TransactionReadService(IUnitOfWork uow, ITransactionRepository transactionRepository) : base(uow, transactionRepository)
        {
        }
    }
}
