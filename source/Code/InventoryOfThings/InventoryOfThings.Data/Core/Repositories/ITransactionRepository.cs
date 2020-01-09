using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core.Domain;

namespace InventoryOfThings.Data.Core.Repositories
{
    public interface ITransactionRepository : IRepository<Transaction>
    {
        Task<List<Transaction>> GetAllTransactionsAsync();

        Task<List<Transaction>> GetAllTransactionByRfidTagAndProductId(Guid productId, string rfidTag);

        Task<List<Transaction>> GetAllTransactionByRfidTag(string rfidTag);
    }
}
