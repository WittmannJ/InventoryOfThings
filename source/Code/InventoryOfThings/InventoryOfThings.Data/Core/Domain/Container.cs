using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Core.Domain
{
    public class Container : Component
    {
        #region Properties
        
        // lol
        public List<Component> Children { get; set; }
        #endregion
    }
}
