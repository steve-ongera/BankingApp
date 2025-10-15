using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingApp
{
    // ========== MODELS ==========
    class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public List<Account> Accounts { get; set; } = new();
    }

    class Account
    {
        public int AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public List<Transaction> Transactions { get; set; } = new();
    }

    class Transaction
    {
        public string Type { get; set; }  // Deposit / Withdraw
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }

    // ========== MAIN APP ==========
    class Program
    {
        static List<Customer> Customers = new();
        static int nextCustomerId = 1;
        static int nextAccountNumber = 1001;

        static void Main()
        {
            Console.WriteLine("=== Simple Banking System ===");
            while (true)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Register Customer");
                Console.WriteLine("2. Create Account");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. View Balance");
                Console.WriteLine("6. View Transactions");
                Console.WriteLine("7. Exit");
                Console.Write("\nChoose an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": RegisterCustomer(); break;
                    case "2": CreateAccount(); break;
                    case "3": Deposit(); break;
                    case "4": Withdraw(); break;
                    case "5": ViewBalance(); break;
                    case "6": ViewTransactions(); break;
                    case "7": return;
                    default: Console.WriteLine("Invalid option."); break;
                }
            }
        }

        static void RegisterCustomer()
        {
            Console.Write("Enter full name: ");
            string name = Console.ReadLine();
            Console.Write("Enter email: ");
            string email = Console.ReadLine();

            var customer = new Customer
            {
                Id = nextCustomerId++,
                FullName = name,
                Email = email
            };

            Customers.Add(customer);
            Console.WriteLine($"Customer '{name}' registered successfully with ID: {customer.Id}");
        }

        static void CreateAccount()
        {
            var customer = FindCustomer();
            if (customer == null) return;

            var account = new Account { AccountNumber = nextAccountNumber++, Balance = 0 };
            customer.Accounts.Add(account);
            Console.WriteLine($"Account {account.AccountNumber} created for {customer.FullName}");
        }

        static void Deposit()
        {
            var account = FindAccount();
            if (account == null) return;

            Console.Write("Enter amount to deposit: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                account.Balance += amount;
                account.Transactions.Add(new Transaction { Type = "Deposit", Amount = amount });
                Console.WriteLine($"Deposited {amount:C} successfully.");
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }

        static void Withdraw()
        {
            var account = FindAccount();
            if (account == null) return;

            Console.Write("Enter amount to withdraw: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if (account.Balance >= amount)
                {
                    account.Balance -= amount;
                    account.Transactions.Add(new Transaction { Type = "Withdraw", Amount = amount });
                    Console.WriteLine($"Withdrawn {amount:C} successfully.");
                }
                else
                {
                    Console.WriteLine("Insufficient balance!");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }

        static void ViewBalance()
        {
            var account = FindAccount();
            if (account != null)
                Console.WriteLine($"Current balance: {account.Balance:C}");
        }

        static void ViewTransactions()
        {
            var account = FindAccount();
            if (account == null) return;

            Console.WriteLine($"\nTransactions for Account {account.AccountNumber}:");
            foreach (var t in account.Transactions)
                Console.WriteLine($"{t.Date:g} - {t.Type}: {t.Amount:C}");
        }

        // ========== HELPERS ==========
        static Customer FindCustomer()
        {
            Console.Write("Enter customer ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var customer = Customers.FirstOrDefault(c => c.Id == id);
                if (customer == null)
                    Console.WriteLine("Customer not found.");
                return customer;
            }
            Console.WriteLine("Invalid ID.");
            return null;
        }

        static Account FindAccount()
        {
            Console.Write("Enter customer ID: ");
            if (int.TryParse(Console.ReadLine(), out int customerId))
            {
                var customer = Customers.FirstOrDefault(c => c.Id == customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found.");
                    return null;
                }

                if (!customer.Accounts.Any())
                {
                    Console.WriteLine("Customer has no accounts.");
                    return null;
                }

                Console.Write("Enter account number: ");
                if (int.TryParse(Console.ReadLine(), out int accNo))
                {
                    var account = customer.Accounts.FirstOrDefault(a => a.AccountNumber == accNo);
                    if (account == null)
                        Console.WriteLine("Account not found.");
                    return account;
                }
            }

            Console.WriteLine("Invalid input.");
            return null;
        }
    }
}
