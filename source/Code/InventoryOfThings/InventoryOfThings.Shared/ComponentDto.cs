using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Shared
{
    public class ComponentDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ShortDescription { get; set; }

        //public Guid? QR { get; set; }
        // Für Testzwecke wird ein String als QR-Code verwendet. Im produktiv Betrieb brauchen wir eine GUID.
        public string QR { get; set; }

        public Guid? ParentId { get; set; }

        public string DiscriminatorValue { get; set; }
    }
}
