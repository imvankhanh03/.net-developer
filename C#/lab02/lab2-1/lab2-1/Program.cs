string id, name;
double mark1, mark2, mark3, average;
DateTime Birthday;

Console.Write("Nhap ma so: ");
id = Console.ReadLine();
Console.Write("Nhap ten: ");
name = Console.ReadLine();
Console.Write("Nhap ngay sinh: ");
Birthday = Convert.ToDateTime(Console.ReadLine());
Console.Write("Nhap diem mon 1: ");
mark1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Nhap diem mon 2: ");
mark2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Nhap diem mon 3: ");
mark3 = Convert.ToDouble(Console.ReadLine());

average = (mark1 + mark2 + mark3) / 3;

Console.WriteLine("Ma so: {0}", id);
Console.WriteLine("Ho ten: {0}", name);
Console.WriteLine("Ngay sinh: {0:dd/MM/yyyy}", Birthday);
Console.WriteLine("Diem 1: {0:N}, Diem 2: {1:N}, Diem 3: {2:N}", mark1, mark2, mark3);
Console.WriteLine("Diem trung bình: {0:N}", average);