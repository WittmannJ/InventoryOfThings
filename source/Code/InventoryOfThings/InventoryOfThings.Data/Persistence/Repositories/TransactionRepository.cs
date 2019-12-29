using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InventoryOfThings.Data.Persistence.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(InventoryOfThingsContext context) : base(context)
        {
        }

        public async Task<List<Transaction>> GetAllTransactionsAsync()
        {
            return await this.Context.Transactions.Include(r => r.Product).ToListAsync();
        }
    }
}
