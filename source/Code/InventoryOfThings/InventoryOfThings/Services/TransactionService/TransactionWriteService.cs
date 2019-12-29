using System;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;
using OfficeOpenXml.FormulaParsing.Utilities;

namespace InventoryOfThings.Services.TransactionService
{
    public class TransactionWriteService : GenericTransactionService, ITransactionWriteService
    {
        public TransactionWriteService(IUnitOfWork uow, ITransactionRepository transactionRepository) : base(uow, transactionRepository)
        {
        }

        public async Task<bool> CreateTransactionAsync(Transaction transactionToCreate)
        {
            if (transactionToCreate == null)
            {
                throw new ArgumentNullException("The Transaction object cannot be null");

            }

            if (transactionToCreate.Id.Equals(Guid.Empty))
            {
                throw new ArgumentException("The Transaction Guid cannot be Empty!");

            }

            _transactionRepository.AddAsync(transactionToCreate);

            var success = await _unitOfWork.CompleteAsync();

            return success > 0;
        }
    }
}
