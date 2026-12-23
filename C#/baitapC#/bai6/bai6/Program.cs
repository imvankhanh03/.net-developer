Console.Write("Nhap nam: ");
int year = Convert.ToInt32(Console.ReadLine());

if(year < 0)
{
    Console.WriteLine("Moi nhap lai nam: ");
} else if(year % 400 == 0 || year % 4 == 0 && year % 100 != 0)
{
    Console.WriteLine($"{year} la nam nhuan.");
} else
{
    Console.WriteLine($"{year} khong phai nam nhuan.");
}