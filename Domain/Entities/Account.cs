using Domain.Events;
using System;

namespace Domain.Entities
{
    public class Account
    {
        public string AccountNumber { get; private set; }
        public decimal Balance { get; private set; }

        // Evento con delegado genérico Action
        public event Action<object, TransactionEventArgs>? OnTransaction;

        public Account(string accountNumber, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            Balance += amount;
            OnTransaction?.Invoke(this, new TransactionEventArgs("Depósito", amount, Balance));
        }

        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
                throw new InvalidOperationException("Fondos insuficientes.");
            Balance -= amount;
            OnTransaction?.Invoke(this, new TransactionEventArgs("Retiro", amount, Balance));
        }
    }
}
