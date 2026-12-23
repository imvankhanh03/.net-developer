Console.Write("Nhap ho ten: ");
string name = Console.ReadLine();
Console.Write("Nhap tuoi: ");
int age = int.Parse(Console.ReadLine());
Console.Write("Nhap gioi tinh: ");
string gioitinh = Console.ReadLine();
Console.Write("Nhap chieu cao: ");
double chieucao = Convert.ToDouble(Console.ReadLine());
Console.Write("Nhap dia chi: ");
string address = Console.ReadLine();

Console.WriteLine("Thong tin ca nhan");
Console.WriteLine("Ho ten: {0}", name);
Console.WriteLine("Tuoi: {0}", age);
Console.WriteLine("Gioi tinh: " + gioitinh);
Console.WriteLine("Chieu cao: " + chieucao);
Console.WriteLine("Dia chi: {0}", address);
