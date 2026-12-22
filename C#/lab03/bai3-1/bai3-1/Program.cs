using bai3_1;

// thiết lập lương cơ bản chung cho toàn bộ nhân viên
Employee.BasicSalary = 2_340_000;

var emp1 = new Employee(1, "Nguyen Van A", 1998, 2.5);
var emp2 = new Employee
{
    Id = 2,
    Name = "Tran Van B",
    SalaryLevel = 3.0
};

emp1.Display();
emp2.Display();

// Khi đổi BasicSalary chung, cả emp1 và emp2 đều tự cập nhật thu nhập
Console.WriteLine("== Sau khi tang luong co ban ==");
Employee.BasicSalary = 3_000_000;
emp1.Display();
emp2.Display();