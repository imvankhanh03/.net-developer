Console.WriteLine("Hinh a:");

for (int i = 1; i <= 6; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("* ");
    }

    Console.WriteLine();
}

Console.WriteLine("Hinh b");

for (int i = 6; i >= 1; i--)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("* ");
    }

    Console.WriteLine();
}

Console.WriteLine("Hinh c");

for (int i = 1; i <= 6; i++)
{
    // In khoang trang
    for (int j = 1; j <= 6 - i; j++)
    {
        Console.Write(" ");
    }

    // In dau *
    for (int j = 1; j <= 2 * i - 1; j++)
    {
        Console.Write("* ");
    }

    Console.WriteLine();
}