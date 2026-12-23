int a, b, c, max;
Console.Write("Nhap a: ");
a = Convert.ToInt32(Console.ReadLine());
Console.Write("Nhap b: ");
b = Convert.ToInt32(Console.ReadLine());
Console.Write("Nhap c: ");
c = Convert.ToInt32(Console.ReadLine());

max = a;
if (b > max) max = b;
if (c > max) max = c;

Console.WriteLine($"So lon nhat trong {a}, {b}, {c} la {max}");