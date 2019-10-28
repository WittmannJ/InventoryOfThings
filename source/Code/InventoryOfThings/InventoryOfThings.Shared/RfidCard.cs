using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Shared
{
    
        public class RfidCard
        {
            public string Id { get; set; }

            public RfidCard(string Id)
            {
                this.Id = Id;
            }
        }
    
}
