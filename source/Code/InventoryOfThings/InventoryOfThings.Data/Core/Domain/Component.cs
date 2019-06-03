using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryOfThings.Data.Core.Domain
{
    public class Component
    {
        #region Properties
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ShortDescription { get; set; }

        public Guid? QR { get; set; }

        // TODO: Container als Parent, da Produkt kein Parent sein kann
        //public Component? Parent { get; set; }
        #endregion
    }
}
