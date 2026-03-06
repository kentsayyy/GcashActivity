using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace GcashActivity
{
	internal class Program
	{
		static List<User> users = new List<User>();

		static void Main(string[] args)
		{
			while (true)
			{
				Console.WriteLine("\n=== GCASH BANK SYSTEM ===");
				Console.WriteLine("press backspace key to back.\n");
				Console.WriteLine("1. Register");
				Console.WriteLine("2. Login");
				Console.WriteLine("3. Exit");
			string mainInput = ReadInputWithBack("Choose: ", out bool mainBack);
			if (mainBack) continue;
			if (!int.TryParse(mainInput, out int choice)) continue;

			if (choice == 1) Register();
			else if (choice == 2) Login();
			else if (choice == 3) break;
			}
		}

		static void Register()
		{
			// Registration na may field navigation and restart on validation failure
			string Firstname = null, Middlename = null, Lastname = null, mobile = null, pin = null, tier = null;
			double deposit = 0;
			int step = 0;
			while (true)
			{
				switch (step)
				{
					case 0: // First Name
						{
						string input = ReadInputWithBack("First Name: ", out bool back);
						if (back) { return; }
							if (string.IsNullOrWhiteSpace(input) || !input.All(c => char.IsLetter(c) || c == ' ' || c == '.'))
							{
								Console.WriteLine("Error: First name can only contain letters, spaces, and period (e.g., S.). Restarting registration...");
								step = 0; // restart
								break;
							}
							Firstname = input;
							step++;
						}
						break;
					case 1: // Middle Name
						{
							string input = ReadInputWithBack("Middle Name: ", out bool back);
							if (back) { step--; break; }
							if (string.IsNullOrWhiteSpace(input) || !input.All(c => char.IsLetter(c) || c == ' ' || c == '.'))
							{
								Console.WriteLine("Error: Middle name can only contain letters, spaces, and period (e.g., S.). Restarting registration...");
								step = 0; break;
							}
							Middlename = input; step++; }
						break;
					case 2: // Last Name
						{
							string input = ReadInputWithBack("Last Name: ", out bool back);
							if (back) { step--; break; }
							if (string.IsNullOrWhiteSpace(input) || !input.All(c => char.IsLetter(c) || c == ' ' || c == '.'))
							{ Console.WriteLine("Error: Last name can only contain letters, spaces, and period (e.g., S.). Restarting registration..."); step = 0; break; }
							Lastname = input; step++; }
						break;
					case 3: // Mobile
						{
							string input = ReadInputWithBack("Enter 11-digit Mobile Number: ", out bool back);
							if (back) { step--; break; }
							string cleaned = (input ?? "").Replace(" ", "");
					if (cleaned.Length != 11 || !cleaned.All(char.IsDigit))
					{ Console.WriteLine("Error: Mobile number must be 11 digits. Restarting registration..."); step = 0; break; }
					if (!cleaned.StartsWith("09"))
					{ Console.WriteLine("Error: Mobile number must start with 09. Restarting registration..."); step = 0; break; }
							if (users.Any(u => u.MobileNumber == cleaned)) { Console.WriteLine("Error: Mobile number already exists. Restarting registration..."); step = 0; break; }
							mobile = cleaned; step++; }
						break;
					case 4: // Initial Deposit
						{
							string input = ReadInputWithBack("Initial Deposit (Min 500): ", out bool back);
							if (back) { step--; break; }
							double val;
							if (!double.TryParse(input, out val) || val < 500) { Console.WriteLine("Error: Minimum initial deposit is P500. Restarting registration..."); step = 0; break; }
							deposit = val; step++; }
						break;
					case 5: // PIN
						{
							string input = ReadInputWithBack("Create 4-digit PIN: ", out bool back);
							if (back) { step--; break; }
							if (input.Length != 4 || !input.All(char.IsDigit)) { Console.WriteLine("Error: PIN must be exactly 4 digits. Restarting registration..."); step = 0; break; }
							pin = input; step++; }
						break;
					case 6: // Tier
						{
							string input = ReadInputWithBack("Choose Tier (1: Basic [10k Limit], 2: Premium [50k Limit]): ", out bool back);
							if (back) { step--; break; }
							string chosen = input;
							string t = chosen == "1" ? "Basic" : chosen == "2" ? "Premium" : null;
							if (t == null) { Console.WriteLine("Invalid tier selection. Restarting registration..."); step = 0; break; }
							tier = t; step++; }
						break;
					default:
						// complete
						{
							string fullName = $"{Firstname} {Middlename} {Lastname}";
							users.Add(new User(fullName, mobile, pin, deposit, tier));
							Console.WriteLine();
							Console.WriteLine($"Registration Successful! Welcome {Firstname}.");
							// Verification Option
							Console.Write("Do you want to verify your account now? (Y/N): ");
							string verifyChoice = Console.ReadLine()?.Trim().ToUpper();
							if (verifyChoice == "Y")
							{
								var user = users.First(u => u.MobileNumber == mobile);
								user.VerifyAccount();
								Console.WriteLine("Your account has been verified successfully!");
							}
							else
							{
								Console.WriteLine("You can verify your account later from your menu.");
							}
							return;
						}
				}
			}
		}

		static void Login()
		{
			// Login with back-navigation: mobile -> pin
			int step = 0;
			string mobile = null, pin = null;
			User found = null;
			while (true)
			{
				switch (step)
				{
					case 0:
						{
					string input = ReadInputWithBack("Enter Mobile Number: ", out bool back);
					if (back) { return; }
							if (string.IsNullOrWhiteSpace(input)) { Console.WriteLine("Mobile number cannot be empty."); break; }
							mobile = input.Replace(" ", "");
					// validate format: 11 digits and starts with 09
					if (mobile.Length != 11 || !mobile.All(char.IsDigit) || !mobile.StartsWith("09"))
					{
						Console.WriteLine("Error: Mobile number must be 11 digits and start with 09.");
						break;
					}
					found = users.FirstOrDefault(u => u.MobileNumber == mobile);
					if (found == null) { Console.WriteLine("User not found."); break; }
							step++; }
						break;
					case 1:
						{
							string input = ReadInputWithBack("Enter PIN: ", out bool back);
							if (back) { step--; break; }
							pin = input;
							if (found.Login(pin)) { UserMenu(found); return; }
							// pag login failed, remain at PIN (or allow retry)
							break; }
				}
			}
		}

		// Helper: read input char-by-char; if backspace pressed on empty input, return null and set back=true
		static string ReadInputWithBack(string prompt, out bool back)
		{
			Console.Write(prompt);
			var sb = new StringBuilder();
			back = false;
			while (true)
			{
				var key = Console.ReadKey(true);
				if (key.Key == ConsoleKey.Enter)
				{
					Console.WriteLine();
					return sb.ToString();
				}
				else if (key.Key == ConsoleKey.Backspace)
				{
					if (sb.Length > 0)
					{
						sb.Length -= 1;
						Console.Write("\b \b");
					}
					else
					{
						// signal back to previous field
						back = true;
						Console.WriteLine();
						// clear any quickly repeated key events so caller doesn't immediately receive another back
						ClearPendingKeys();
						return null;
					}
				}
				else
				{
					// show and append printable chars
					char c = key.KeyChar;
					if (!char.IsControl(c))
					{
						sb.Append(c);
						Console.Write(c);
					}
				}
			}
		}

		// Consume any pending key events and add a short debounce delay
		static void ClearPendingKeys()
		{
			while (Console.KeyAvailable)
			{
				Console.ReadKey(true);
			}
			Thread.Sleep(150);
		}

		static void UserMenu(User user)
		{
			while (true)
			{
				Console.WriteLine($"\n--- {user.Name.ToUpper()}'S MENU ---");
				Console.WriteLine($"Tier: {user.Tier}");
				Console.WriteLine($"Remaining Daily Send Limit: P{user.GetRemainingDailyLimit():F2}");
				Console.WriteLine($"Current Balance: P{user.Balance:F2}");
				Console.WriteLine($"Loyalty Points: {user.GetPoints()}");
				Console.WriteLine($"Account Verified: {(user.IsVerified ? "Yes" : "No")}");

				Console.WriteLine("1. Cash In (Max 50k)");
				Console.WriteLine("2. Send Money (With P15 Fee)");
				Console.WriteLine("3. Show Balance");
				Console.WriteLine("4. Show Transactions");
			Console.WriteLine("5. Redeem Loyalty Points");
			Console.WriteLine("6. View Spending Analytics");
			Console.WriteLine("7. Verify Account");
			Console.WriteLine("8. Logout");
			string choiceInput = ReadInputWithBack("Choose: ", out bool backChoice);
			if (backChoice) return;
			if (!int.TryParse(choiceInput, out int choice)) continue;

			if (choice == 1)
			{
				string amtInput = ReadInputWithBack("Amount: ", out bool backAmt);
				if (backAmt) continue;
				if (!double.TryParse(amtInput, out double amt) || amt <= 0)
				{
					Console.WriteLine("Invalid amount.");
					continue;
				}
				user.CashIn(amt, "Manual Cash In");
			}
				else if (choice == 2)
				{
					if (!user.IsVerified)
					{
						Console.WriteLine("You must verify your account before sending money.");
						continue;
					}

				string recInput = ReadInputWithBack("Receiver Mobile: ", out bool backRec);
				if (backRec) continue;
				string recMob = (recInput ?? "").Replace(" ", "");
				var receiver = users.FirstOrDefault(u => u.MobileNumber == recMob);

				if (receiver == null || receiver == user)
				{
					Console.WriteLine("Invalid receiver.");
					continue;
				}

				string amtInput2 = ReadInputWithBack("Amount: ", out bool backAmt2);
				if (backAmt2) continue;
				if (!double.TryParse(amtInput2, out double amt) || amt <= 0)
				{
					Console.WriteLine("Invalid amount.");
					continue;
				}

				string category = ReadInputWithBack("Enter Category (Food, Bills, Shopping, Transfer): ", out bool backCat);
				if (backCat) continue;
				user.SendMoney(receiver, amt, category);
				}
				else if (choice == 3) user.ShowBalance();
				else if (choice == 4) user.ShowTransactions();
				else if (choice == 5) user.RedeemPoints();
				else if (choice == 6) user.ShowSpendingReport();
				else if (choice == 7) // Verify Account
				{
					if (user.IsVerified)
					{
						Console.WriteLine("Your account is already verified.");
					}
					else
					{
					string pinInput = ReadInputWithBack("Enter your 4-digit PIN to verify account: ", out bool backPin);
					if (backPin) continue;
					if (user.ValidatePin(pinInput))
					{
						user.VerifyAccount();
					}
					else
					{
						Console.WriteLine("Incorrect PIN. Account verification failed.");
					}
					}
				}
				else break;
			}
		}
	}
}