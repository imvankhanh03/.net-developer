Console.Write("Nhap so thu nhat: ");
double a = double.Parse(Console.ReadLine()!);

Console.Write("Nhap phep tinh (+, -, *, /): ");
string op = Console.ReadLine()!;

Console.Write("Nhap so thu hai: ");
double b = double.Parse(Console.ReadLine()!);

double result = op switch
{
    "+" => a + b,
    "-" => a - b,
    "*" => a * b,
    "/" => b != 0 ? a / b : throw new DivideByZeroException("Khong chia duoc cho 0"),
    _ => throw new Exception("Phep tinh khong hop le")
};

Console.WriteLine($"Ket qua: {result}");
