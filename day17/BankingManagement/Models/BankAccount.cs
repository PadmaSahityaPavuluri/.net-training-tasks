
using System;
using System.Collections.Generic;

namespace BankingManagement.Models
{
    public class BankAccount
    {
        // Instance Variables
        public long accountNumber;
        public string accountHolderName = "";
        public decimal balance;
        public string accountType = "";
        public int age;
        public char gender;
        public bool isActive;

        // Static Variables
        public static string bankName = "ABC Bank";
        public static int totalAccounts = 0;
        public static int totalTransactions = 0;

        // Constants
        public const decimal MINIMUM_BALANCE = 500m;
        public const decimal MAXIMUM_WITHDRAWAL = 25000m;

        // Readonly Field
        public readonly DateTime accountCreatedDate;

        // Transaction History
        public List<Transaction> transactions = new List<Transaction>();
        private static int nextTransactionId = 1;

        // Constructor
        public BankAccount()
        {
            accountCreatedDate = DateTime.Now;
        }

        // Create Account
        public void CreateAccount()
        {
            Console.WriteLine("\n===== CREATE BANK ACCOUNT =====");

            long number;

            Console.Write("Enter Account Number: ");

            while (!long.TryParse(Console.ReadLine(), out number) ||
                   !ValidateAccountNumber(number))
            {
                Console.Write("Invalid account number. Enter again: ");
            }

            accountNumber = number;

            Console.Write("Enter Account Holder Name: ");
            accountHolderName = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(accountHolderName))
            {
                Console.Write("Name cannot be empty. Enter again: ");
                accountHolderName = Console.ReadLine() ?? "";
            }

            decimal initialBalance;

            Console.Write("Enter Initial Balance: ");

            while (!decimal.TryParse(Console.ReadLine(), out initialBalance) ||
                   initialBalance < MINIMUM_BALANCE)
            {
                Console.Write("Minimum balance is Rs. 500. Enter again: ");
            }

            balance = initialBalance;

            Console.Write("Enter Age: ");

            while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
            {
                Console.Write("Enter a valid age: ");
            }

            Console.Write("Enter Gender (M/F): ");
            gender = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();

            while (gender != 'M' && gender != 'F')
            {
                Console.Write("Enter M or F only: ");
                gender = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();
            }

            Console.WriteLine("\nSelect Account Type:");
            Console.WriteLine("1. Savings Account");
            Console.WriteLine("2. Current Account");
            Console.WriteLine("3. Salary Account");

            int choice;

            while (!int.TryParse(Console.ReadLine(), out choice) ||
                   choice < 1 || choice > 3)
            {
                Console.Write("Invalid choice. Select 1, 2 or 3: ");
            }

            switch (choice)
            {
                case 1:
                    accountType = "Savings";
                    break;

                case 2:
                    accountType = "Current";
                    break;

                case 3:
                    accountType = "Salary";
                    break;
            }

            isActive = true;
            totalAccounts++;

            Console.WriteLine("\nAccount created successfully!");
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"Account Holder: {accountHolderName}");
        }

        // Validate Account Number
        public static bool ValidateAccountNumber(long number)
        {
            return number >= 1000000000 && number <= 9999999999;
        }

        // Deposit
        public void Deposit(decimal amount)
        {
            if (!isActive)
            {
                Console.WriteLine("Account is inactive.");
            }
            else if (amount > 0)
            {
                decimal previousBalance = balance;

                balance += amount;

                AddTransaction("Deposit", amount);

                Console.WriteLine($"Previous Balance: Rs. {previousBalance}");
                Console.WriteLine($"Deposit Amount: Rs. {amount}");
                Console.WriteLine($"Updated Balance: Rs. {balance}");
                Console.WriteLine("Deposit successful!");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than zero.");
            }
        }

        // Withdraw - Nested if-else
        public void Withdraw(decimal amount)
        {
            if (!isActive)
            {
                Console.WriteLine("Account is inactive.");
            }
            else
            {
                if (amount <= 0)
                {
                    Console.WriteLine("Invalid withdrawal amount.");
                }
                else if (amount > MAXIMUM_WITHDRAWAL)
                {
                    Console.WriteLine("Maximum withdrawal limit is Rs. 25000.");
                }
                else if (amount > balance)
                {
                    Console.WriteLine("Insufficient balance.");
                }
                else if (balance - amount < MINIMUM_BALANCE)
                {
                    Console.WriteLine("Minimum balance of Rs. 500 required.");
                }
                else
                {
                    decimal previousBalance = balance;

                    balance -= amount;

                    AddTransaction("Withdrawal", amount);

                    Console.WriteLine($"Previous Balance: Rs. {previousBalance}");
                    Console.WriteLine($"Withdrawal Amount: Rs. {amount}");
                    Console.WriteLine($"Updated Balance: Rs. {balance}");
                    Console.WriteLine("Withdrawal successful!");
                }
            }
        }

        // Add Transaction
        private void AddTransaction(string type, decimal amount)
        {
            transactions.Add(new Transaction(
                nextTransactionId++,
                type,
                amount,
                balance
            ));

            totalTransactions++;
        }

        // Check Balance
        public decimal CheckBalance()
        {
            return balance;
        }

        // Customer Category
        public string GetCustomerCategory()
        {
            if (balance >= 100000)
                return "Platinum";
            else if (balance >= 50000)
                return "Gold";
            else if (balance >= 10000)
                return "Silver";
            else
                return "Regular";
        }

        // Display Account Details
        public void DisplayAccountDetails()
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine("          BANK ACCOUNT DETAILS");
            Console.WriteLine("====================================");

            Console.WriteLine($"Bank Name       : {bankName}");
            Console.WriteLine($"Account Number  : {accountNumber}");
            Console.WriteLine($"Account Holder  : {accountHolderName}");
            Console.WriteLine($"Account Type    : {accountType}");
            Console.WriteLine($"Age             : {age}");
            Console.WriteLine($"Gender          : {gender}");
            Console.WriteLine($"Account Balance : Rs. {balance}");
            Console.WriteLine($"Account Status  : {(isActive ? "Active" : "Inactive")}");
            Console.WriteLine($"Customer Type   : {GetCustomerCategory()}");
            Console.WriteLine($"Account Created : {accountCreatedDate}");
        }

        // Display Transactions - foreach
        public void DisplayTransactions()
        {
            Console.WriteLine("\n===== TRANSACTION HISTORY =====");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            foreach (Transaction transaction in transactions)
            {
                transaction.DisplayTransaction();
            }
        }

        // Switch Expression - Interest Rate
        public decimal GetInterestRate()
        {
            return accountType switch
            {
                "Savings" => 4.0m,
                "Current" => 0.0m,
                "Salary" => 3.5m,
                _ => 0.0m
            };
        }

        // Pass by Value
        public static decimal CalculateAnnualInterest(
            decimal amount, decimal rate)
        {
            decimal interest = amount * rate / 100;

            return interest;
        }

        // Calculate Interest
        public void CalculateInterest()
        {
            decimal rate = GetInterestRate();

            decimal interest = CalculateAnnualInterest(balance, rate);

            Console.WriteLine("\n===== ANNUAL INTEREST =====");
            Console.WriteLine($"Account Balance: Rs. {balance}");
            Console.WriteLine($"Interest Rate: {rate}%");
            Console.WriteLine($"Interest Amount: Rs. {interest}");
            Console.WriteLine($"Original Balance: Rs. {balance}");
        }

        // For Loop - 5 Year Compound Interest
        public void DisplayFiveYearProjection()
        {
            decimal projectedBalance = balance;
            decimal rate = GetInterestRate();

            Console.WriteLine("\n===== 5 YEAR BALANCE PROJECTION =====");

            for (int year = 1; year <= 5; year++)
            {
                projectedBalance += projectedBalance * rate / 100;

                Console.WriteLine(
                    $"Year {year}: Rs. {projectedBalance:F2}");
            }
        }

        // Ref Parameter
        public static void UpdateBalance(
            ref decimal currentBalance, decimal amount)
        {
            currentBalance += amount;
        }

        // Out Parameters - Loan Calculation
        public static void CalculateLoanDetails(
            decimal principal,
            decimal rate,
            int years,
            out decimal totalInterest,
            out decimal totalRepayment,
            out decimal monthlyInstallment)
        {
            totalInterest = (principal * rate * years) / 100;

            totalRepayment = principal + totalInterest;

            monthlyInstallment = totalRepayment / (years * 12);
        }

        // Transfer Amount
        public void TransferAmount(BankAccount receiver, decimal amount)
        {
            if (!isActive || !receiver.isActive)
            {
                Console.WriteLine("Both accounts must be active.");
                return;
            }

            if (accountNumber == receiver.accountNumber)
            {
                Console.WriteLine("Cannot transfer to the same account.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Invalid transfer amount.");
                return;
            }

            if (amount > MAXIMUM_WITHDRAWAL)
            {
                Console.WriteLine("Maximum transfer amount is Rs. 25000.");
                return;
            }

            if (balance - amount < MINIMUM_BALANCE)
            {
                Console.WriteLine("Insufficient balance or minimum balance requirement not met.");
                return;
            }

            decimal senderPreviousBalance = balance;
            decimal receiverPreviousBalance = receiver.balance;

            balance -= amount;
            receiver.balance += amount;

            AddTransaction("Transfer Sent", amount);
            receiver.AddTransaction("Transfer Received", amount);

            Console.WriteLine("\nTransfer successful!");
            Console.WriteLine($"Sender Previous Balance: Rs. {senderPreviousBalance}");
            Console.WriteLine($"Sender Updated Balance: Rs. {balance}");
            Console.WriteLine($"Receiver Previous Balance: Rs. {receiverPreviousBalance}");
            Console.WriteLine($"Receiver Updated Balance: Rs. {receiver.balance}");
        }

        // Display Bank Name
        public static void DisplayBankName()
        {
            Console.WriteLine("====================================");
            Console.WriteLine($"       WELCOME TO {bankName}");
            Console.WriteLine("====================================");
        }

        // Display Bank Statistics
        public static void DisplayBankStatistics()
        {
            Console.WriteLine("\n===== BANK STATISTICS =====");
            Console.WriteLine($"Bank Name: {bankName}");
            Console.WriteLine($"Total Accounts Created: {totalAccounts}");
            Console.WriteLine($"Total Transactions: {totalTransactions}");
        }

        // Display Menu
        public static void DisplayMenu()
        {
            Console.WriteLine("\n====================================");
            Console.WriteLine("          ABC BANK MENU");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Display Account Details");
            Console.WriteLine("5. Check Balance");
            Console.WriteLine("6. Transaction History");
            Console.WriteLine("7. Calculate Interest and Loan");
            Console.WriteLine("8. Transfer Money");
            Console.WriteLine("9. Bank Statistics");
            Console.WriteLine("10. Exit");
            Console.WriteLine("====================================");
        }
    }
}
