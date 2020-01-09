using System;
using System.Collections.Generic;
using System.Linq;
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
            return await this.Context.Transactions.ToListAsync();
        }

        public async Task<List<Transaction>> GetAllTransactionByRfidTagAndProductId(Guid productId, string rfidTag)
        {
            return await this.Context.Transactions.Where(b => b.RfidTagId == rfidTag)
                .Where(b => b.ProductId.Equals(productId)).ToListAsync();
        }

        public async Task<List<Transaction>> GetAllTransactionByRfidTag(string rfidTag)
        {
                return await this.Context.Transactions.Where(b => b.RfidTagId == rfidTag).ToListAsync();
        }
    }
}
