using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Shared
{
    public class ContainerDto
    {
        
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ShortDescription { get; set; }

        public Guid? QR { get; set; }

        //public virtual List<ContainerContainer> Containers { get; set; }

        public List<ProductDto> Products { get; set; }

        public ContainerDto Parent { get; set; }

        public Guid? ParentID { get; set; }
    }
}
