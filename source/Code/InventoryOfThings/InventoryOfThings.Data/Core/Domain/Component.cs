//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations.Schema;
//using System.Text;

//namespace InventoryOfThings.Data.Core.Domain
//{
//    public class Component
//    {
//        #region Properties
//        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//        public Guid Id { get; set; }

//        public string Name { get; set; }

//        public string Description { get; set; }

//        public string ShortDescription { get; set; }

//        //public Guid? QR { get; set; }
//        // Für Testzwecke wird ein String als QR-Code verwendet. Im produktiv Betrieb brauchen wir eine GUID.
//        public string QR { get; set; }

//        public virtual Component Parent { get; set; }

//        public Guid? ParentId { get; set; }

//        public string DiscriminatorValue
//        {
//            get
//            {
//                return this.GetType().Name.Split('_')[0];
//            }
//        }
//        #endregion
//    }
//}
