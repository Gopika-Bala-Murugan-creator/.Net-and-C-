using System;
using System.Collections.Generic;
using System.Text;

namespace SmartBankingSystem.Models;

public class Transaction
{
    public int AccountNumber { get; set; }
    public string Type { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}
