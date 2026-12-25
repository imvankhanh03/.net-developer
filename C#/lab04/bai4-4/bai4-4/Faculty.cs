using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_4
{
    public class Faculty : Employee
    {
        public string OfficeHours { get; set; }
        public string Rank { get; set; }

        public Faculty(
            string name,
            string phone,
            string email,
            string department,
            decimal salary,
            DateTime dateHired,
            string officeHours,
            string rank)
            : base(name, phone, email, department, salary, dateHired)
        {
            OfficeHours = officeHours;
            Rank = rank;
        }

        // Tinh tien thuong
        public override decimal CalculateBonus()
        {
            return 1000 + 0.05m * Salary;
        }

        // Tinh so tuan nghi phep
        public override int CalculateVacation()
        {
            int yearsWorked = DateTime.Today.Year - DateHired.Year;

            // Dieu chinh neu chua den ngay ky niem tuyen dung
            if (DateTime.Today < DateHired.AddYears(yearsWorked))
            {
                yearsWorked--;
            }

            if (yearsWorked > 3)
            {
                if (Rank.Equals(
                    "Senior Lecturer",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return 6;
                }

                return 5;
            }

            return 4;
        }

        public override string ToString()
        {
            return base.ToString()
                + $" - Department: {Department}"
                + $" - Office Hours: {OfficeHours}"
                + $" - Rank: {Rank}";
        }
    }
}
