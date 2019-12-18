using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Shared
{
    public class ProductDto
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Zwischen 3 und 100 Zeichen!")]
        public string Name { get; set; }

        public string Description { get; set; }

        public string ShortDescription { get; set; }

        [Required]
        public bool IsWorking { get; set; } = true; 

        [Required]
        public bool IsAvailable { get; set; } = true;

        [Required]
        [Range(0, Int16.MaxValue, ErrorMessage = "Wert muss größer als 0 sein!")]
        public int? Amount { get; set; } = 1;

        public string Picture { get; set; }
        
        public Guid? QR { get; set; }

        public string Location { get; set; }
    }
}
