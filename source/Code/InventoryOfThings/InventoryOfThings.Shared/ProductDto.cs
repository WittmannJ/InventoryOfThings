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
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string ShortDescription { get; set; }

        [Required]
        public string QR { get; set; }

        public Guid? ParendId { get; set; }

        public string DiscriminatorValue { get; set; }


        [Required]
        public bool IsWorking { get; set; }

        [Required]
        public bool IsAvailable { get; set; }

        [Required]
        public int? Amount { get; set; }

        
        public string Picture { get; set; }
    }
}
