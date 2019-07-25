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
        #endregion
    }
}
