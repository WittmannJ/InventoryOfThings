using System;

namespace InventoryOfThings.Shared
{
    public enum TransactionType
    {
        Return = 0,
        Rent = 1
    }

    public class TransactionDto
    {
        public Guid Id { get; set; }

        public DateTime TimeStamp { get; set; }

        public Guid ProductId { get; set; }

        public TransactionType TransactionType { get; set; }

        public int Amount { get; set; }

        public string RfidTagId { get; set; }
    }
}
