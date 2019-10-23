using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace InventoryOfThings.Data.Core.Domain
{
    public class Container
    {
        #region Properties
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ShortDescription { get; set; }

        public Guid? QR { get; set; }
        
        //public virtual List<ContainerContainer> Containers { get; set; }

        public virtual List<ContainerProduct> Products { get; set; }

        public virtual Container Parent { get; set; }

        public Guid? ParentID { get; set; }
        #endregion
    }
}
