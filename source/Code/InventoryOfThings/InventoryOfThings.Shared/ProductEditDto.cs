using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using InventoryOfThings.Shared.Helper;

namespace InventoryOfThings.Shared
{
    public class ProductEditDto
    {
        private bool _isAvailable;

        public Guid Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Zwischen 3 und 100 Zeichen!")]
        public string Name { get; set; }

        public string Description { get; set; }

        public string ShortDescription { get; set; }

        [Required]
        public bool IsWorking { get; set; } = true;

        [Required]
        public bool IsAvailable
        {
            get { return this.AmountAvailable > 0; }
            set { _isAvailable = value; }
        }

        [Required]
        [Range(0, Int16.MaxValue)]
        public int AmountAvailable { get; set; }

        [Required]
        [Range(0, Int16.MaxValue)]
        public int AmountRent { get; set; }

        public string Picture { get; set; }

        public Guid? QR { get; set; }

        public string Location { get; set; }
    }
}
