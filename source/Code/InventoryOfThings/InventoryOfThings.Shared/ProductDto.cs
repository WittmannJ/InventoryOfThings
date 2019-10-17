using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Shared
{
    public class ProductDto : ComponentDto
    {
        public bool IsWorking { get; set; }

        public bool IsAvailable { get; set; }

        public int? Amount { get; set; }

        public string Picture { get; set; }
    }
}
