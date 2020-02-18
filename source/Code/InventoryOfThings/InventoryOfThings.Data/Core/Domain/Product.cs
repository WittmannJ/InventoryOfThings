using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryOfThings.Data.Core.Domain
{
    public class Product
    {
        #region Properties
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ShortDescription { get; set; }

        public bool IsWorking { get; set; }

        public bool IsAvailable { get; set; }

        //public int? Amount { get; set; }

        public int AmountAvailable { get; set; }

        public int AmountRent { get; set; }

        public string Picture { get; set; }
        
        public Guid? QR { get; set; }

        public DateTime? LastCheckedOn { get; set; }
        #endregion
    }
}
