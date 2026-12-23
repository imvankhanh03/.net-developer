Console.Write("Nhap so nguyen duong N: ");
if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
{
    Console.WriteLine("N phai la so nguyen duong (> 0).");
    return;
}

// Cach 1: Vong lap for (dung long de tranh tran int khi N lon)
long sumLoop = 0;
for (int i = 1; i <= n; i++)
{
    sumLoop += i;
}

// Cach 2: Cong thuc Gauss (ep long truoc khi nhan de tranh tran)
long sumFormula = (long)n * (n + 1) / 2;

Console.WriteLine($"Tong tu 1 den {n} (for): {sumLoop}");
Console.WriteLine($"Tong tu 1 den {n} (cong thuc): {sumFormula}");
