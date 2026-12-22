string id, name, address;
DateTime Birthday;
decimal salary, bonus, totalsalary;

Console.Write("Nhap ma so:");
id = Console.ReadLine();
Console.Write("Nhap ten: ");
name = Console.ReadLine();
Console.Write("Nhap dia chi: ");
address = Console.ReadLine();
Console.Write("Nhap ngay sinh: ");
Birthday = Convert.ToDateTime(Console.ReadLine());
Console.Write("Nhap luong co ban: ");
salary = Convert.ToDecimal(Console.ReadLine());
Console.Write("Nhap thuong: ");
bonus = Convert.ToDecimal(Console.ReadLine());

totalsalary = salary + bonus;

Console.WriteLine("Thong tin nhan vien");
Console.WriteLine("Ma so {0}", id);
Console.WriteLine("Ho ten: {0}", name);
Console.WriteLine("Dia chi: " + address);
Console.WriteLine("Ngay sinh: {0:dd/MM/yyyy}", Birthday);
Console.WriteLine("Luong co ban: {0}", salary);
Console.WriteLine("Luong thuong: {0}", bonus);
Console.WriteLine("Tong luong: {0}", totalsalary);