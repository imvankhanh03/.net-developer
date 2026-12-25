List<string> students = new List<string>();

// Them sinh vien
students.Add("Nguyen Van A");
students.Add("Tran Van B");
students.Add("Le Van C");

// Hien thi danh sach
Console.WriteLine("Danh sach sinh vien:");

foreach (string student in students)
{
    Console.WriteLine(student);
}

// Tim sinh vien
string searchName = "Tran Van B";

if (students.Contains(searchName))
{
    Console.WriteLine("Tim thay sinh vien: " + searchName);
}
else
{
    Console.WriteLine("Khong tim thay!");
}

// Xoa sinh vien
students.Remove("Le Van C");

Console.WriteLine("Danh sach sau khi xoa:");

foreach (string student in students)
{
    Console.WriteLine(student);
}2