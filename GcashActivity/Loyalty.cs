using System;
using System.Collections.Generic;

namespace GcashActivity
{
    class LoyaltyManager
    {
        private int points;

        public LoyaltyManager(int initial = 0)
        {
            points = initial;
        }

        public int GetPoints() => points;

        public void AddPoints(int p)
        {
            if (p <= 0) return;
            points += p;
        }

        // Redeem points: 100 points = Php50
        // Returns the cashback amount (0 if nothing redeemed)
        public double Redeem(List<Transaction> transactions)
        {
            if (points < 100)
            {
                Console.WriteLine("Not enough points to redeem. (100 points = ₱50)");
                return 0;
            }

            int redeemSets = points / 100;
            double cashback = redeemSets * 50;

            points -= redeemSets * 100;

            if (transactions != null)
            {
                transactions.Add(new Transaction("Cashback", cashback, "Redeemed loyalty points"));
            }

            Console.WriteLine($"Redeemed Php{cashback:F2} cashback!");
            return cashback;
        }
    }
}
