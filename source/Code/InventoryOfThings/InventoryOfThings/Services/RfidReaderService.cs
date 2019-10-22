using InventoryOfThings.Data.Persistence;
using InventoryOfThings.Shared;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services
{
    public class RfidReaderService : IRfidReaderService
    {
        private readonly AppDbContext appDbContext;

        public RfidReaderService(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        
        public async Task<bool> AddId(string id)
        {
            await appDbContext.rfidCards.AddAsync(new RfidCard(id));
            return await appDbContext.SaveChangesAsync() > 0;
        }

        public async Task<List<RfidCard>> GetIds()
        {
            return await appDbContext.rfidCards.ToListAsync();
        }

        
    }
}
