using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;

namespace InventoryOfThings.Services.TransactionService
{
    public class TransactionWriteService : GenericTransactionService, ITransactionWriteService
    {
        public TransactionWriteService(IUnitOfWork uow, ITransactionRepository transactionRepository) : base(uow, transactionRepository)
        {
        }
    }
}
