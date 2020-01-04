using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Shared
{

    //ZU Container Klasse vielleicht noch ein Attribut "Anzahl" hinzufügen?

    public class ContainerDto
    {
        
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public string ShortDescription { get; set; }

       // [Required]
        public Guid? QR { get; set; }

        //public virtual List<ContainerContainer> Containers { get; set; }

        //public List<ProductDto> Products { get; set; }

        //public ContainerDto Parent { get; set; }

        public Guid? ParentID { get; set; }

        public Guid? ParentQR { get; set; }

        public string ParentName { get; set; }
    }
}
