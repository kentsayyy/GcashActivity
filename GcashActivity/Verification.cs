using System;

namespace GcashActivity
{
    public class VerificationManager
    {
        public bool IsVerified { get; private set; } = false;

        public void VerifyAccount()
        {
            if (IsVerified)
            {
                Console.WriteLine("Account is already verified.");
            }
            else
            {
                IsVerified = true;
                Console.WriteLine("Account has been verified successfully!");
            }
        }
    }
}
