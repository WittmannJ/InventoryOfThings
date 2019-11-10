using InventoryOfThings.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services
{
    public interface IRfidReaderService
    {
        Task<List<RfidCard>> GetIds();
        Task<bool> AddId(string id);        

        Task<ProductDto> getFirstProduct();

        bool SaveRfidId(string rfidId);

        string getLastScannedRfidId();

        public event Action OnChange;
    }
}
