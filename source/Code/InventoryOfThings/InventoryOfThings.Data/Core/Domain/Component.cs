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

        public Component Parent { get; set; }

        //[Display(AutoGenerateField = false)]
        public string DiscriminatorValue
        {
            get
            {
                return this.GetType().Name.Split('_')[0];
            }
        }
        #endregion
    }
}
