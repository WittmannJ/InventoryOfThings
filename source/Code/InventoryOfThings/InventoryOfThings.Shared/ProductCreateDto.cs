using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using InventoryOfThings.Shared.Helper;

namespace InventoryOfThings.Shared
{
    public class ProductCreateDto
    {
        private bool _isAvailable;

        public Guid Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name should be between 3 and 100 characters!")]
        public string Name { get; set; }

        public string Description { get; set; }

        [StringLength(120, MinimumLength = 3, ErrorMessage = "Short description should be between 3 and 120 characters!")]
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
        [Range(1, Int16.MaxValue)]
        public int AmountAvailable { get; set; } = 1;

        [Required]
        [Range(0, Int16.MaxValue)]
        public int AmountRent { get; set; } = 0;

        public string Picture { get; set; }

        public Guid? QR { get; set; }

        public string Location { get; set; }

        public DateTime? LastCheckedOn { get; set; }
    }
}
