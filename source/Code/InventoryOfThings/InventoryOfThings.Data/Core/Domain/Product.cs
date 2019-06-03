using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Core.Domain
{
    public enum Category
    {
        A = 0,
        B = 1, 
        C = 2
    }

    public enum Condition
    {
        Defective = 0,
        Working = 1
    }
    public class Product : Component
    {
        #region Properties
        public Category Category { get; set; }

        public Condition Condition { get; set; }
        public bool IsAvailable { get; set; }

        public int? Amount { get; set; }

        public string Picture { get; set; }

        #endregion
    }
}
