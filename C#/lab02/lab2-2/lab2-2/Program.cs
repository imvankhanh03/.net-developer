string name;
int number;
double money = 0;

Console.Write("Nhap ten thue bao: ");
name = Console.ReadLine();
Console.Write("Nhap so dien su dung: ");
number = Convert.ToInt32(Console.ReadLine());

if(number <= 30)
{
    money = 30;
}
else if(number > 30 && number <= 50)
{
    money = 30 + (money - 30) * 1.2; 
}
else if(money >= 50)
{
    money = 30 + 20 * 1.2 + (money - 50) * 1.5;
}

Console.WriteLine("Ho va ten: {0}", name);
Console.WriteLine("So dien su dung: {0}", money);
Console.WriteLine("So tien: {0:C}", money);