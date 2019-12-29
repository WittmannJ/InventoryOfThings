using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;

namespace InventoryOfThings.Services.TransactionService
{
    public class GenericTransactionService
    {
        protected readonly ITransactionRepository _transactionRepository;

        protected readonly IUnitOfWork _unitOfWork;

        public GenericTransactionService(IUnitOfWork uow, ITransactionRepository transactionRepository)
        {
            _unitOfWork = uow;
            _transactionRepository = transactionRepository;
        }
    }
}
