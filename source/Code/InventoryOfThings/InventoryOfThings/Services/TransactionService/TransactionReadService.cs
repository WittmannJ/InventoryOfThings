using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GridMvc.Server;
using GridShared;
using GridShared.Utility;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace InventoryOfThings.Services.TransactionService
{
    public class TransactionReadService : GenericTransactionService, ITransactionReadService
    {
        public TransactionReadService(IUnitOfWork uow, ITransactionRepository transactionRepository) : base(uow, transactionRepository)
        {
        }

        public async Task<List<Transaction>> GetTransactionsAsync()
        {
            return await _transactionRepository.GetAllTransactionsAsync();
        }

        public async Task<List<Transaction>> GetAllTransactionByRfidTagAndProductId(Guid productId, string rfidTag)
        {
            return await _transactionRepository.GetAllTransactionByRfidTagAndProductId(productId, rfidTag);
        }

        /// <summary>
        /// Creates a GridServer for Transactions with specific configurations and returns the item to display.
        /// </summary>
        /// <param name="columns"> Specific columns which should be displayed </param>
        /// <param name="query"> Specific query</param>
        /// <returns> List of Transactions which should be displayed </returns>
        public async Task<ItemsDTO<Transaction>> GetTransactionsGridRowsAsync(Action<IGridColumnCollection<Transaction>> columns,
            QueryDictionary<StringValues> query)
        {
            var server = new GridServer<Transaction>((await GetTransactionsAsync()).OrderByDescending(b => b.TimeStamp), new QueryCollection(query),
                    false, "transactionsGrid", columns, 15)
                .Sortable()
                .SetStriped(true)
                .WithGridItemsCount()
                .Searchable(true, false)
                .ChangePageSize(true);

            // return items to displays
            return server.ItemsToDisplay;
        }
    }
}
