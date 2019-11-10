using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services
{
    public interface IAppState
    {
        void SetRfidCard(string rfidTagId);
        public event Action OnChange;
    }
}
