Console.Write("Nhap a: ");
double a = double.Parse(Console.ReadLine()!);
Console.Write("Nhap b: ");
double b = double.Parse(Console.ReadLine()!);
Console.Write("Nhap c: ");
double c = double.Parse(Console.ReadLine()!);

if (a == 0)
{
    if (b == 0)
        Console.WriteLine(c == 0 ? "Vo so nghiem" : "Vo nghiem");
    else
        Console.WriteLine($"Phuong trinh bac nhat, x = {-c / b:F2}");
    return;
}

double delta = b * b - 4 * a * c;

if (delta < 0)
    Console.WriteLine("Vo nghiem");
else if (delta == 0)
    Console.WriteLine($"Nghiem kep x = {-b / (2 * a):F2}");
else
{
    double sqrtDelta = Math.Sqrt(delta);
    double x1 = (-b + sqrtDelta) / (2 * a);
    double x2 = (-b - sqrtDelta) / (2 * a);
    Console.WriteLine($"x1 = {x1:F2}, x2 = {x2:F2}");
}
