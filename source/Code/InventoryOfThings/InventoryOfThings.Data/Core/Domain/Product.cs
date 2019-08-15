using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Core.Domain
{
    public class Product : Component
    {
        #region Properties
        public bool IsWorking { get; set; }

        public bool IsAvailable { get; set; }

        public int? Amount { get; set; }

        public string Picture { get; set; }

        //This property should include information about potential dangers of the respective device e.g. soldering tools, etc.
        //public string SpecialInstructions { get; set; }
        #endregion
    }
}
