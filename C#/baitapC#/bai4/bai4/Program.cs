Console.Write("Nhap so: ");
int a = Convert.ToInt32(Console.ReadLine());

if(a < 0)
{
    Console.WriteLine("Moi nhap lai.");
}
else if (a % 2 == 0)
{
    Console.WriteLine($"{a} la so chan.");
}
else
{
    Console.WriteLine($"{a} la so le.");
}