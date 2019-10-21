using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Shared
{
    public class ProductDto : ComponentDto
    {
        [Required]
        public bool IsWorking { get; set; }

        [Required]
        public bool IsAvailable { get; set; }

        [Required]
        public int? Amount { get; set; }

        
        public string Picture { get; set; }
    }
}
