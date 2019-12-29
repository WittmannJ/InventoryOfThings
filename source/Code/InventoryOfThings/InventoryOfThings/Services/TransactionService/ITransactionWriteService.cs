using System.Threading.Tasks;
using InventoryOfThings.Data.Core.Domain;

namespace InventoryOfThings.Services.TransactionService
{
    public interface ITransactionWriteService
    {
        Task<bool> CreateTransactionAsync(Transaction transactionToCreate);
    }
}
