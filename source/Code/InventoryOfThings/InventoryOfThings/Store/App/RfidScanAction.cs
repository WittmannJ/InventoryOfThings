using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Store.App
{
    public class RfidScanAction
    {
        public string newRfidTagId { get; }
        public RfidScanAction(string newRfidTagId)
        {
            this.newRfidTagId = newRfidTagId;
        }

    }
}
