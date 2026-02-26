using System;
using System.Collections.Generic;
using System.Text;

namespace SmartBankingSystem.Models;

public class SavingsAccount : Account
{
    public SavingsAccount(int accNo, string name, decimal balance)
        : base(accNo, name, balance)
    {
    }

    public void AddInterest()
    {
        Balance += Balance * 0.04m;
    }
}