Console.Write("Nhap N: ");
int n = int.Parse(Console.ReadLine()!);

bool isPrime = n >= 2;
for (int i = 2; i * i <= n && isPrime; i++)
{
    if (n % i == 0) isPrime = false;
}

Console.WriteLine(isPrime ? $"{n} la so nguyen to" : $"{n} khong phai so nguyen to");
