using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryOfThings.Data.Core.Domain
{
    public enum TransactionType
    {
        Return = 0,
        Rent = 1
    }

    public class Transaction
    {
        #region Properties
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public DateTime TimeStamp { get; set; }

        public Guid ProductId { get; set; }

        public virtual Product Product { get; set; }

        public TransactionType TransactionType { get; set; }

        public int Amount { get; set; }

        public string RfidTagId { get; set; }
        #endregion
    }
}
