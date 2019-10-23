using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace InventoryOfThings.Data.Core.Domain
{
    public class ContainerProduct
    {
        public virtual Product Product { get; set; }

        public Guid ProductId { get; set; }

        public virtual Container Container { get; set; }

        public Guid ContainerId { get; set; }
    }
}
