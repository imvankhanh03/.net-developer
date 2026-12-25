using bai4_1;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. Tài khoản cơ bản
Console.WriteLine("===== ACCOUNT =====");

Account account = new Account(1000000);

account.Deposit(500000);
account.WithDraw(200000);

Console.WriteLine("So du: " + account.GetBalance());


// 2. Tài khoản tiết kiệm
Console.WriteLine("\n===== SAVING ACCOUNT =====");

SavingAccount saving = new SavingAccount(10000000, 0.05m);

Console.WriteLine("So du: " + saving.GetBalance());
Console.WriteLine("Tien lai: " + saving.GetInterest());


// 3. Tài khoản thanh toán
Console.WriteLine("\n===== CHECK ACCOUNT =====");

CheckAccount check = new CheckAccount(1000000, 2000);

check.Deposit(500000);

Console.WriteLine("So du: " + check.GetBalance());

check.WithDraw(200000);

Console.WriteLine("So du: " + check.GetBalance());


// 4. Kiểm tra lỗi
Console.WriteLine("\n===== KIEM TRA LOI =====");

check.WithDraw(2000000);

check.Deposit(-1000);

Console.ReadKey();
    