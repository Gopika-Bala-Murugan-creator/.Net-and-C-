using SmartBankingSystem.Models;
using SmartBankingSystem.Services;

var bank = new BankService();
bool running = true;

while (running)
{
    Console.WriteLine("\n===== SMART BANKING SYSTEM =====");
    Console.WriteLine("1. Create Savings Account");
    Console.WriteLine("2. Deposit");
    Console.WriteLine("3. Withdraw");
    Console.WriteLine("4. View Transactions");
    Console.WriteLine("5. Exit");
    Console.Write("Choose option: ");

    int choice = Convert.ToInt32(Console.ReadLine());

    try
    {
        switch (choice)
        {
            case 1:
                Console.Write("Enter Account Number: ");
                int accNo = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Holder Name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Enter Initial Balance: ");
                decimal balance = Convert.ToDecimal(Console.ReadLine());

                var account = new SavingsAccount(accNo, name, balance);
                bank.AddAccount(account);

                Console.WriteLine("Account created successfully!");
                break;

            case 2:
                Console.Write("Enter Account Number: ");
                int depAcc = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Amount: ");
                decimal depAmount = Convert.ToDecimal(Console.ReadLine());

                var depAccount = bank.Accounts.GetAll()
                    .FirstOrDefault(a => a.AccountNumber == depAcc);

                if (depAccount == null)
                {
                    Console.WriteLine("Account not found!");
                    break;
                }

                depAccount.Deposit(depAmount);
                bank.RecordTransaction(depAcc, "Deposit", depAmount);

                Console.WriteLine("Deposit successful!");
                break;

            case 3:
                Console.Write("Enter Account Number: ");
                int witAcc = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Amount: ");
                decimal witAmount = Convert.ToDecimal(Console.ReadLine());

                var witAccount = bank.Accounts.GetAll()
                    .FirstOrDefault(a => a.AccountNumber == witAcc);

                if (witAccount == null)
                {
                    Console.WriteLine("Account not found!");
                    break;
                }

                witAccount.Withdraw(witAmount);
                bank.RecordTransaction(witAcc, "Withdraw", witAmount);

                Console.WriteLine("Withdrawal successful!");
                break;

            case 4:
                Console.Write("Enter Account Number: ");
                int viewAcc = Convert.ToInt32(Console.ReadLine());

                bank.ShowTransactionHistory(viewAcc);
                break;

            case 5:
                running = false;
                Console.WriteLine("Exiting...");
                break;

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}