using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_4
{
    public class Staff : Employee
    {
        public string Title { get; set; }

        public Staff(
            string name,
            string phone,
            string email,
            string department,
            decimal salary,
            DateTime dateHired,
            string title)
            : base(name, phone, email, department, salary, dateHired)
        {
            Title = title;
        }

        // Tinh tien thuong
        public override decimal CalculateBonus()
        {
            return 0.06m * Salary;
        }

        // Tinh so tuan nghi phep
        public override int CalculateVacation()
        {
            int yearsWorked = DateTime.Today.Year - DateHired.Year;

            if (DateTime.Today < DateHired.AddYears(yearsWorked))
            {
                yearsWorked--;
            }

            if (yearsWorked >= 5)
            {
                return 4;
            }

            return 3;
        }

        public override string ToString()
        {
            return base.ToString()
                + $" - Department: {Department}"
                + $" - Title: {Title}";
        }
    }
}
