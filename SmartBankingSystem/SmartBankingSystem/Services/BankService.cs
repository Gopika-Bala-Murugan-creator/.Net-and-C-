using SmartBankingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartBankingSystem.Services;

public class BankService
{
    public Repository<Account> Accounts { get; } = new();
    public Repository<Transaction> Transactions { get; } = new();

    public void AddAccount(Account account)
    {
        account.LowBalanceEvent += OnLowBalance;
        Accounts.Add(account);
    }

    private void OnLowBalance(Account account)
    {
        Console.WriteLine($"⚠ Warning: Low balance in account {account.AccountNumber}");
    }

    public void RecordTransaction(int accNo, string type, decimal amount)
    {
        Transactions.Add(new Transaction
        {
            AccountNumber = accNo,
            Type = type,
            Amount = amount
        });
    }

    public void ShowTransactionHistory(int accNo)
    {
        var history = Transactions.GetAll()
            .Where(t => t.AccountNumber == accNo)
            .OrderByDescending(t => t.Date);

        foreach (var t in history)
        {
            Console.WriteLine($"{t.Date} - {t.Type} - {t.Amount}");
        }
    }
}