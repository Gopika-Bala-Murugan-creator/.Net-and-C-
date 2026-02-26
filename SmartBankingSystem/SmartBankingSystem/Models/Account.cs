using System;
using System.Collections.Generic;
using System.Text;

namespace SmartBankingSystem.Models;

public abstract class Account
{
    public int AccountNumber { get; set; }
    public string HolderName { get; set; } = string.Empty;
    public decimal Balance { get; protected set; }

    public event Action<Account>? LowBalanceEvent;

    protected Account(int accountNumber, string holderName, decimal balance)
    {
        AccountNumber = accountNumber;
        HolderName = holderName;
        Balance = balance;
    }

    public virtual void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit must be positive");

        Balance += amount;
    }

    public virtual void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Invalid amount");

        if (Balance < amount)
            throw new InvalidOperationException("Insufficient balance");

        Balance -= amount;

        if (Balance < 500)
            LowBalanceEvent?.Invoke(this);
    }

    public override string ToString()
    {
        return $"{AccountNumber} - {HolderName} - Balance: {Balance}";
    }
}