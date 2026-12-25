using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_4
{
    public abstract class Employee : Person
    {
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public DateTime DateHired { get; set; }

        public Employee(
            string name,
            string phone,
            string email,
            string department,
            decimal salary,
            DateTime dateHired)
            : base(name, phone, email)
        {
            Department = department;
            Salary = salary;
            DateHired = dateHired;
        }

        // Tinh tien thuong
        public abstract decimal CalculateBonus();

        // Tinh so tuan nghi phep
        public abstract int CalculateVacation();
    }
}
