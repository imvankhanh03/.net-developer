using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_1
{
    public class Account
    {
        public decimal Balance { get; protected set; }

        // Constructor
        public Account(decimal initialize)
        {
            Balance = initialize;
        }

        // Gửi tiền
        public virtual void Deposit(decimal money)
        {
            if (money <= 0)
            {
                Console.WriteLine("So tien gui khong hop le!");
                return;
            }

            Balance += money;
            Console.WriteLine("Gui tien thanh cong!");
        }

        // Rút tiền
        public virtual void WithDraw(decimal money)
        {
            if (money <= 0)
            {
                Console.WriteLine("So tien rut khong hop le!");
                return;
            }

            if (money > Balance)
            {
                Console.WriteLine("So du khong du!");
                return;
            }

            Balance -= money;
            Console.WriteLine("Rut tien thanh cong!");
        }

        // Lấy số dư
        public virtual decimal GetBalance()
        {
            return Balance;
        }
    }
}
