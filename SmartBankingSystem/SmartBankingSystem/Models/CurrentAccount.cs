using System;
using System.Collections.Generic;
using System.Text;

namespace SmartBankingSystem.Models;

public class CurrentAccount : Account
{
    public decimal OverdraftLimit { get; set; } = 1000;

    public CurrentAccount(int accNo, string name, decimal balance)
        : base(accNo, name, balance)
    {
    }

    public override void Withdraw(decimal amount)
    {
        if (Balance + OverdraftLimit < amount)
            throw new InvalidOperationException("Overdraft limit exceeded");

        Balance -= amount;
    }
}