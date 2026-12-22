
Console.Write("Nhap a: ");
int a = int.Parse(Console.ReadLine());

Console.Write("Nhap b: ");
int b = int.Parse(Console.ReadLine());

Console.Write("Nhap c: ");
int c = int.Parse(Console.ReadLine());

if (a <= 0 || b <= 0 || c <= 0 ||
    a + b <= c || a + c <= b || b + c <= a)
{
    Console.WriteLine("Khong phai tam giac");
}
else
{
    if (a == b && b == c)
    {
        Console.WriteLine("Tam giac deu");
    }
    else if (a * a + b * b == c * c ||
             a * a + c * c == b * b ||
             b * b + c * c == a * a)
    {
        if (a == b || a == c || b == c)
        {
            Console.WriteLine("Tam giac vuong can");
        }
        else
        {
            Console.WriteLine("Tam giac vuong");
        }
    }
    else if (a == b || a == c || b == c)
    {
        Console.WriteLine("Tam giac can");
    }
    else
    {
        Console.WriteLine("Tam giac thuong");
    }
}
