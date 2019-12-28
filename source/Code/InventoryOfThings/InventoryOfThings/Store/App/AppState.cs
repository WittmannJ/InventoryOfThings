using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Store.App
{
    public class AppState
    {
        public string currentRfidTagId { get; }

        public AppState(string currentRfidTagId)
        {
            this.currentRfidTagId = currentRfidTagId;
        }
    }
}
