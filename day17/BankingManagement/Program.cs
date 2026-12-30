
using System;
using System.Collections.Generic;
using System.Linq;
using BankingManagement.Models;

namespace BankingManagement
{
    class Program
    {
        static List<BankAccount> accounts = new List<BankAccount>();

        // Store account PINs
        static Dictionary<long, string> accountPins = new Dictionary<long, string>();

        // Store locked accounts
        static HashSet<long> lockedAccounts = new HashSet<long>();

        static void Main(string[] args)
        {
            Console.Clear();

            BankAccount.DisplayBankName();

            // Console.Read() demonstration
            Console.Write("\nPress any character to demonstrate Console.Read(): ");
            int character = Console.Read();
            Console.WriteLine($"\nInteger value of entered character: {character}");

            // Clear the remaining Enter key from the input buffer
            Console.ReadLine();

            int choice;

            do
            {
                BankAccount.DisplayMenu();

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        CreateNewAccount();
                        break;

                    case 2:
                        DepositMoney();
                        break;

                    case 3:
                        WithdrawMoney();
                        break;

                    case 4:
                        DisplayAccountDetails();
                        break;

                    case 5:
                        CheckAccountBalance();
                        break;

                    case 6:
                        DisplayTransactionHistory();
                        break;

                    case 7:
                        CalculateInterestAndLoan();
                        break;

                    case 8:
                        TransferMoney();
                        break;

                    case 9:
                        BankAccount.DisplayBankStatistics();
                        break;

                    case 10:
                        Console.WriteLine("\nThank you for using ABC Bank!");
                        break;

                    default:
                        Console.WriteLine("Invalid menu choice.");
                        break;
                }

                if (choice != 10)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }

            } while (choice != 10);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Create Account
        static void CreateNewAccount()
        {
            BankAccount account = new BankAccount();

            account.CreateAccount();

            if (accounts.Any(a => a.accountNumber == account.accountNumber))
            {
                BankAccount.totalAccounts--;
                Console.WriteLine("This account number already exists.");
                return;
            }

            string pin;

            Console.Write("Create a 4-digit account PIN: ");

            while (true)
            {
                pin = Console.ReadLine() ?? "";

                if (pin.Length == 4 && pin.All(char.IsDigit))
                {
                    break;
                }

                Console.Write("Invalid PIN. Enter exactly 4 digits: ");
            }

            accounts.Add(account);
            accountPins[account.accountNumber] = pin;

            Console.WriteLine("\nAccount registered successfully!");
            Console.WriteLine($"Total accounts in application: {accounts.Count}");

            if (accounts.Count < 2)
            {
                Console.WriteLine("Create one more account to test transfers.");
            }
        }

        // Find Account
        static BankAccount? FindAccount()
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts available. Create an account first.");
                return null;
            }

            Console.Write("\nEnter Account Number: ");

            if (!long.TryParse(Console.ReadLine(), out long number))
            {
                Console.WriteLine("Invalid account number.");
                return null;
            }

            BankAccount? account = accounts.FirstOrDefault(
                a => a.accountNumber == number);

            if (account == null)
            {
                Console.WriteLine("Account not found.");
            }

            return account;
        }

        // PIN Authentication - Maximum 3 Attempts
        static bool AuthenticateAccount(BankAccount account)
        {
            if (lockedAccounts.Contains(account.accountNumber))
            {
                Console.WriteLine("Account temporarily locked.");
                return false;
            }

            if (!account.isActive)
            {
                Console.WriteLine("Account is inactive.");
                return false;
            }

            int attempts = 0;

            while (attempts < 3)
            {
                Console.Write("Enter your 4-digit PIN: ");

                string enteredPin = Console.ReadLine() ?? "";

                if (accountPins.TryGetValue(account.accountNumber, out string? correctPin)
                    && enteredPin == correctPin)
                {
                    Console.WriteLine("PIN verified successfully!");
                    return true;
                }

                attempts++;

                Console.WriteLine($"Incorrect PIN. Attempts remaining: {3 - attempts}");
            }

            lockedAccounts.Add(account.accountNumber);

            Console.WriteLine("Account temporarily locked after 3 incorrect attempts.");

            return false;
        }

        // Deposit - Multiple Amounts and Continue
        static void DepositMoney()
        {
            BankAccount? account = FindAccount();

            if (account == null || !AuthenticateAccount(account))
                return;

            Console.Write("How many deposit transactions do you want to perform? ");

            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Invalid number of transactions.");
                return;
            }

            for (int i = 1; i <= count; i++)
            {
                Console.Write($"\nEnter deposit amount {i}: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
                    amount <= 0)
                {
                    Console.WriteLine("Invalid amount. Skipping this transaction.");
                    continue;
                }

                account.Deposit(amount);
            }
        }

        // Withdraw
        static void WithdrawMoney()
        {
            BankAccount? account = FindAccount();

            if (account == null || !AuthenticateAccount(account))
                return;

            Console.Write("Enter withdrawal amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                account.Withdraw(amount);
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }

        // Display Account Details
        static void DisplayAccountDetails()
        {
            BankAccount? account = FindAccount();

            if (account == null || !AuthenticateAccount(account))
                return;

            account.DisplayAccountDetails();
        }

        // Check Balance
        static void CheckAccountBalance()
        {
            BankAccount? account = FindAccount();

            if (account == null || !AuthenticateAccount(account))
                return;

            Console.WriteLine($"\nAvailable Balance: Rs. {account.CheckBalance()}");
        }

        // Transaction History
        static void DisplayTransactionHistory()
        {
            BankAccount? account = FindAccount();

            if (account == null || !AuthenticateAccount(account))
                return;

            account.DisplayTransactions();
        }

        // Interest, Ref and Out Demonstrations
        static void CalculateInterestAndLoan()
        {
            BankAccount? account = FindAccount();

            if (account == null || !AuthenticateAccount(account))
                return;

            account.CalculateInterest();

            account.DisplayFiveYearProjection();

            // Ref parameter demonstration
            Console.WriteLine("\n===== REF PARAMETER DEMONSTRATION =====");

            decimal demoBalance = account.balance;

            Console.WriteLine($"Balance before ref method: Rs. {demoBalance}");

            BankAccount.UpdateBalance(ref demoBalance, 1000m);

            Console.WriteLine($"Balance after adding Rs. 1000: Rs. {demoBalance}");
            Console.WriteLine("Actual account balance is unchanged.");

            // Out parameter demonstration
            Console.WriteLine("\n===== LOAN CALCULATION =====");

            Console.Write("Enter loan principal: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal principal) ||
                principal <= 0)
            {
                Console.WriteLine("Invalid loan principal.");
                return;
            }

            Console.Write("Enter annual interest rate: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal rate) ||
                rate < 0)
            {
                Console.WriteLine("Invalid interest rate.");
                return;
            }

            Console.Write("Enter loan duration in years: ");

            if (!int.TryParse(Console.ReadLine(), out int years) || years <= 0)
            {
                Console.WriteLine("Invalid loan duration.");
                return;
            }

            BankAccount.CalculateLoanDetails(
                principal,
                rate,
                years,
                out decimal totalInterest,
                out decimal totalRepayment,
                out decimal monthlyInstallment
            );

            Console.WriteLine($"\nTotal Interest: Rs. {totalInterest}");
            Console.WriteLine($"Total Repayment: Rs. {totalRepayment}");
            Console.WriteLine($"Monthly Installment: Rs. {monthlyInstallment:F2}");
        }

        // Transfer Money
        static void TransferMoney()
        {
            Console.WriteLine("\n===== MONEY TRANSFER =====");

            BankAccount? sender = FindAccount();

            if (sender == null || !AuthenticateAccount(sender))
                return;

            Console.Write("Enter receiver account number: ");

            if (!long.TryParse(Console.ReadLine(), out long receiverNumber))
            {
                Console.WriteLine("Invalid receiver account number.");
                return;
            }

            BankAccount? receiver = accounts.FirstOrDefault(
                a => a.accountNumber == receiverNumber);

            if (receiver == null)
            {
                Console.WriteLine("Receiver account not found.");
                return;
            }

            if (sender.accountNumber == receiver.accountNumber)
            {
                Console.WriteLine("Cannot transfer money to the same account.");
                return;
            }

            if (!receiver.isActive)
            {
                Console.WriteLine("Receiver account is inactive.");
                return;
            }

            Console.Write("Enter transfer amount: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
                amount <= 0)
            {
                Console.WriteLine("Invalid transfer amount.");
                return;
            }

            if (amount > BankAccount.MAXIMUM_WITHDRAWAL)
            {
                Console.WriteLine("Maximum transfer amount is Rs. 25000.");
                return;
            }

            if (sender.balance - amount < BankAccount.MINIMUM_BALANCE)
            {
                Console.WriteLine("Insufficient balance or minimum balance requirement not met.");
                return;
            }

            sender.Withdraw(amount);
            receiver.Deposit(amount);

            Console.WriteLine("\nTransfer completed successfully!");
            Console.WriteLine($"Sender Balance: Rs. {sender.balance}");
            Console.WriteLine($"Receiver Balance: Rs. {receiver.balance}");
        }
    }
}
