using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GridShared;
using GridShared.Utility;
using InventoryOfThings.Data.Core.Domain;
using Microsoft.Extensions.Primitives;

namespace InventoryOfThings.Services.TransactionService
{
    public interface ITransactionReadService
    {
        Task<List<Transaction>> GetTransactionsAsync();

        Task<List<Transaction>> GetTransactionsByRfidTagIdAsync(string RfidTagId);

        Task<List<Transaction>> GetAllTransactionByRfidTagAndProductId(Guid productId, string rfidTag);

        Task<ItemsDTO<Transaction>> GetTransactionsGridRowsAsync(Action<IGridColumnCollection<Transaction>> columns,
            QueryDictionary<StringValues> query, string rfidTagId, bool isAdmin);
    }
}
