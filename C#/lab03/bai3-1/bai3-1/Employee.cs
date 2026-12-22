using System;
using System.Collections.Generic;
using System.Text;

namespace bai3_1
{
    public class Employee
    {
        // trường dùng chung cho mọi đối tượng Employee
        public static double BasicSalary { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public int YearOfBirth { get; set; }
        public double SalaryLevel { get; set; }

        public Employee() 
        {

        }

        public Employee(int id, string name, int yearOfBirth, double salarylevel) 
        {
            this.Id = id;
            this.Name = name;
            this.YearOfBirth = yearOfBirth;
            this.SalaryLevel = salarylevel;
        }

        public double GetInCome() => SalaryLevel * BasicSalary;

        public void Display()
        {
            Console.WriteLine(
            $"ID: {Id} | Ten: {Name} | Nam sinh: {YearOfBirth} | " +
            $"Luong co ban: {BasicSalary:N0} | Thu nhap: {GetInCome():N0}"
        );
        }

    }
}
