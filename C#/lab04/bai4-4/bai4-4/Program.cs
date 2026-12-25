using bai4_4;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. Tao Student
Student student = new Student(
    "Nguyen Van Nam",
    "0901234567",
    "nam@gmail.com",
    "Computer Science"
);

// 2. Tao Faculty
Faculty faculty = new Faculty(
    "Tran Van An",
    "0912345678",
    "an@gmail.com",
    "Information Technology",
    20000,
    DateTime.Today.AddYears(-6),
    "Monday - Friday",
    "Senior Lecturer"
);

// 3. Tao Staff
Staff staff = new Staff(
    "Le Thi Hoa",
    "0987654321",
    "hoa@gmail.com",
    "Human Resources",
    15000,
    DateTime.Today.AddYears(-6),
    "Manager"
);

// Hien thi Student
Console.WriteLine("===== STUDENT =====");
Console.WriteLine(student.ToString());

// Hien thi Faculty
Console.WriteLine("\n===== FACULTY =====");
Console.WriteLine(faculty.ToString());
Console.WriteLine("Salary: " + faculty.Salary);
Console.WriteLine("Bonus: " + faculty.CalculateBonus());
Console.WriteLine("Vacation: " + faculty.CalculateVacation() + " weeks");

// Hien thi Staff
Console.WriteLine("\n===== STAFF =====");
Console.WriteLine(staff.ToString());
Console.WriteLine("Salary: " + staff.Salary);
Console.WriteLine("Bonus: " + staff.CalculateBonus());
Console.WriteLine("Vacation: " + staff.CalculateVacation() + " weeks");

// Da hinh
Console.WriteLine("\n===== POLYMORPHISM =====");

List<Employee> employees = new List<Employee>();

employees.Add(faculty);
employees.Add(staff);

foreach (Employee employee in employees)
{
    Console.WriteLine(employee.Name);
    Console.WriteLine("Bonus: " + employee.CalculateBonus());
    Console.WriteLine("Vacation: " + employee.CalculateVacation());
    Console.WriteLine("--------------------");
}