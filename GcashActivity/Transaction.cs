using System;

namespace GcashActivity
{
	class Transaction
	{
		public string Details { get; set; }
		public double Amount { get; set; }
		public DateTime Date { get; set; }
		public string Type { get; set; }
		public string Category { get; set; }

		public Transaction(string type, double amount, string details, string category = "General")
		{
			this.Type = type;
			this.Amount = amount;
			this.Details = details;
			this.Category = category;
			this.Date = DateTime.Now;
		}

		public void Display()
		{
			Console.WriteLine($"[{Date:yyyy-MM-dd HH:mm}] {Type}: P{Amount:F2} - {Details} | Category: {Category}");
		}
	}
}