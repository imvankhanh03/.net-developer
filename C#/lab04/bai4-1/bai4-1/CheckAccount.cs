using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_1
{
    public class CheckAccount : Account
    {
        public decimal FeeTransfer { get; set; }

        // Constructor
        public CheckAccount(decimal balance, decimal feeTransfer)
            : base(balance)
        {
            FeeTransfer = feeTransfer;
        }

        // Gửi tiền và trừ phí
        public override void Deposit(decimal money)
        {
            if (money <= 0)
            {
                Console.WriteLine("So tien gui khong hop le!");
                return;
            }

            base.Deposit(money);

            Balance -= FeeTransfer;

            Console.WriteLine("Da tru phi giao dich: " + FeeTransfer);
        }

        // Rút tiền và trừ phí
        public override void WithDraw(decimal money)
        {
            if (money <= 0)
            {
                Console.WriteLine("So tien rut khong hop le!");
                return;
            }

            if (money + FeeTransfer > Balance)
            {
                Console.WriteLine("So du khong du de rut tien va tra phi!");
                return;
            }

            base.WithDraw(money);

            Balance -= FeeTransfer;

            Console.WriteLine("Da tru phi giao dich: " + FeeTransfer);
        }

        // Lấy số dư
        public override decimal GetBalance()
        {
            return Balance;
        }
    }
}
