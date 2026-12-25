using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_1
{
    public class SavingAccount : Account
    {
        public decimal Rate { get; set; }

        // Constructor
        public SavingAccount(decimal initialize, decimal rate)
            : base(initialize)
        {
            Rate = rate;
        }

        // Tính tiền lãi
        public decimal GetInterest()
        {
            return Balance * Rate;
        }
    }
}
