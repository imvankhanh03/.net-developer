using System;
using System.Collections.Generic;
using System.Text;

namespace bai13
{
    public abstract class Employee
    {
        public int Id { get; }
        public string Name { get; protected set; }
        public decimal BaseSalary { get; protected set; }

        protected Employee(int id, string name, decimal baseSalary)
        {
            if (id <= 0) throw new ArgumentException("Id phai > 0.", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ten khong hop le.", nameof(name));
            if (baseSalary < 0) throw new ArgumentOutOfRangeException(nameof(baseSalary));

            Id = id;
            Name = name.Trim();
            BaseSalary = baseSalary;
        }

        public abstract decimal CalculateSalary();
    }
}
