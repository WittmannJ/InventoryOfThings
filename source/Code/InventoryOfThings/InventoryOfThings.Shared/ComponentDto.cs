using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Shared
{
    public class ComponentDto
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string ShortDescription { get; set; }

        //public Guid? QR { get; set; }
        // Für Testzwecke wird ein String als QR-Code verwendet. Im produktiv Betrieb brauchen wir eine GUID.
        [Required]
        public string QR { get; set; }

        public Guid? ParentId { get; set; }

        public string DiscriminatorValue { get; set; }
    }
}
