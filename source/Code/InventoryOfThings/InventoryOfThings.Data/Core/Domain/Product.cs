using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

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

        public int? Amount { get; set; }

        public string Picture { get; set; }
        
        public string QR { get; set; }

        public virtual Container Container { get; set; }

        public Guid? ContainerId { get; set; }

        //This property should include information about potential dangers of the respective device e.g. soldering tools, etc.
        //public string SpecialInstructions { get; set; }
        #endregion

    }
}
