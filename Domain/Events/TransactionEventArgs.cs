using System;

namespace Domain.Events
{
    public class TransactionEventArgs : EventArgs
    {
        public string Type { get; }
        public decimal Amount { get; }
        public decimal NewBalance { get; }

        public TransactionEventArgs(string type, decimal amount, decimal newBalance)
        {
            Type = type;
            Amount = amount;
            NewBalance = newBalance;
        }
    }
}
