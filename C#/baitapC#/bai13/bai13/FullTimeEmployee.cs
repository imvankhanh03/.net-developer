using System;
using System.Collections.Generic;
using System.Text;

namespace bai13
{
    public sealed class FullTimeEmployee : Employee
    {
        public decimal Bonus { get; }

        public FullTimeEmployee(int id, string name, decimal baseSalary, decimal bonus)
            : base(id, name, baseSalary)
        {
            Bonus = bonus < 0 ? throw new ArgumentOutOfRangeException(nameof(bonus)) : bonus;
        }

        public override decimal CalculateSalary() => BaseSalary + Bonus;
    }
}
