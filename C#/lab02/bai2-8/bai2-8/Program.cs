Console.Write("Nhap so tien gui (VND): ");
if (!decimal.TryParse(Console.ReadLine(), out decimal principal) || principal <= 0)
{
    Console.WriteLine("So tien gui khong hop le.");
    return;
}

Console.Write("Nhap lai suat nam (%): ");
if (!double.TryParse(Console.ReadLine(), out double annualRate) || annualRate < 0)
{
    Console.WriteLine("Lai suat khong hop le.");
    return;
}

Console.Write("Nhap so thang gui: ");
if (!int.TryParse(Console.ReadLine(), out int months) || months <= 0)
{
    Console.WriteLine("So thang khong hop le.");
    return;
}

decimal monthlyRate = (decimal)(annualRate / 12.0 / 100.0);
decimal balance = principal;
decimal totalInterest = 0m;

Console.WriteLine("\nThang | Tien goc + lai (dau ky) | Tien lai thang");
for (int month = 1; month <= months; month++)
{
    decimal startBalance = balance;
    decimal monthlyInterest = startBalance * monthlyRate;

    balance += monthlyInterest;
    totalInterest += monthlyInterest;

    Console.WriteLine($"{month,5} | {startBalance,23:N1} | {monthlyInterest,14:N1}");
}

Console.WriteLine($"\nSo du cuoi ky: {balance:N2}d");
Console.WriteLine($"Tong tien lai cuoi ky: {totalInterest:N2}d");
