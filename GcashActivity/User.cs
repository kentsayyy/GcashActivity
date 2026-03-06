using System;
using System.Collections.Generic;
using System.Linq;

namespace GcashActivity
{
    class User
	{
		public string Name { get; private set; }
		public string MobileNumber { get; private set; }
		private string Pin;
		public double Balance { get; private set; }
		private bool isLocked;
		private int LoginAttempts;
		public string Tier { get; private set; }

		private double DailyTotalSent;
		private DateTime LastTransactionDate;

		private List<Transaction> transactions;
		public IReadOnlyList<Transaction> Transactions => transactions;

        private VerificationManager verification;
        private LoyaltyManager loyalty;

		public User(string name, string mobile, string pin, double initialDeposit, string tier)
		{
			this.Name = name;
			this.MobileNumber = mobile;
			this.Pin = pin;
			this.Balance = initialDeposit;
			this.Tier = tier;
			this.isLocked = false;
			this.LoginAttempts = 0;
            this.transactions = new List<Transaction>();
            this.LastTransactionDate = DateTime.Now;
            this.loyalty = new LoyaltyManager();
            this.verification = new VerificationManager();

			this.transactions.Add(new Transaction("Initial Deposit", initialDeposit, "Account Opening"));
		}

        // Track verification (delegated to VerificationManager)
        public bool IsVerified => verification.IsVerified;

        // Method to verify account (delegated)
        public void VerifyAccount()
        {
            verification.VerifyAccount();
        }


		public bool ValidatePin(string inputPin)
		{
			return inputPin == Pin;
		}

		public bool Login(string enteredPin)
		{
			if (this.isLocked)
			{
				Console.WriteLine("Account is locked. Please contact support.");
				return false;
			}

			if (this.Pin == enteredPin)
			{
				this.LoginAttempts = 0;
				Console.WriteLine($"Welcome back, {Name}!");
				return true;
			}

			this.LoginAttempts++;
			Console.WriteLine("Incorrect PIN.");
			if (this.LoginAttempts >= 3)
			{
			this.isLocked = true;
				Console.WriteLine("CRITICAL: Account locked due to security risks.");
			}
			return false;
		}

		// Expose lock state for UI handling
		public bool IsLocked => isLocked;

		public void CashIn(double amount, string details)
		{
			if (amount <= 0) { Console.WriteLine("Amount must be positive."); return; }
			if (amount > 50000) { Console.WriteLine("Transaction failed: Max Cash-In is Php50,000."); return; }

			this.Balance += amount;
			this.transactions.Add(new Transaction("Cash In", amount, details));
			Console.WriteLine($"Success! New Balance: Php{this.Balance}");
		}

		public void SendMoney(User receiver, double amount, string category = "General")
		{
			if (!IsVerified)
			{
				Console.WriteLine("You must verify your account before sending money."); return;
			}

			if (receiver == this)
			{
				Console.WriteLine("You cannot send money to yourself.");
				return;
			}

			if (DateTime.Today > LastTransactionDate.Date)
			{
				DailyTotalSent = 0;
				LastTransactionDate = DateTime.Today;
			}

			double limit = (Tier == "Premium") ? 50000 : 10000;
			double fee = 15;

			if (amount <= 0)
			{
				Console.WriteLine("Invalid amount.");
				return;
			}

			if (amount + fee > this.Balance)
			{
				Console.WriteLine("Insufficient balance (including P15 fee).");
				return;
			}

			if (DailyTotalSent + amount > limit)
			{
				Console.WriteLine($"Daily limit exceeded. Remaining today: Php{limit - DailyTotalSent}");
				return;
			}

			this.Balance -= (amount + fee);
			receiver.Balance += amount;
			this.DailyTotalSent += amount;

			this.transactions.Add(new Transaction("Send", amount, $"Sent to {receiver.MobileNumber} (Fee: Php15)", category));
			receiver.transactions.Add(new Transaction("Receive", amount, $"Received from {this.MobileNumber}", category));

            // Add loyalty points: 1 point per ₱100 sent (delegated to LoyaltyManager)
            int earnedPoints = (int)(amount / 100);
            loyalty.AddPoints(earnedPoints);
            Console.WriteLine($"You earned {earnedPoints} loyalty points!");

			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("Transfer Successful!");
			Console.ResetColor();
		}

		public double GetRemainingDailyLimit()
		{
			if (DateTime.Today > LastTransactionDate.Date)
			{
				DailyTotalSent = 0;
				LastTransactionDate = DateTime.Today;
			}

			double limit = (Tier == "Premium") ? 50000 : 10000;
			return limit - DailyTotalSent;
		}

        public void ShowBalance() => Console.WriteLine($"\nUser: {Name} | Current Balance: Php{Balance:F2} | Tier: {Tier} | Points: {loyalty.GetPoints()}");

		public void ShowTransactions()
		{
			Console.WriteLine("\n--- Transaction History ---");
			if (Transactions.Count == 0) Console.WriteLine("No transactions yet.");
			foreach (var t in Transactions) t.Display();
		}

        

        public int GetPoints() => loyalty.GetPoints();

        public void RedeemPoints()
        {
            double cashback = loyalty.Redeem(transactions);
            if (cashback > 0)
            {
                this.Balance += cashback;
            }
        }

        public void ShowSpendingReport()
		{
			Console.WriteLine("\n--- Spending Analytics Report ---");

			var sentTransactions = Transactions.Where(t => t.Type == "Send");
			if (!sentTransactions.Any())
			{
				Console.WriteLine("No spending data available.");
				return;
			}

			var grouped = sentTransactions
				.GroupBy(t => t.Category)
				.Select(g => new { Category = g.Key, Total = g.Sum(t => t.Amount) });

			foreach (var item in grouped)
			{
				Console.WriteLine($"{item.Category}: Php{item.Total:F2}");
			}

			double totalSpent = sentTransactions.Sum(t => t.Amount);
			Console.WriteLine($"Total Spent: Php{totalSpent:F2}");
		}
	}
}