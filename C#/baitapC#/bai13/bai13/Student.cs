using System;
using System.Collections.Generic;
using System.Text;

namespace bai13
{
    public class Student
    {
        public int Id { get;set; }
        public string Name { get; set; }
        public double Gpa { get; private set; }

        public Student(int id, string name, double gpa)
        {
            if (id <= 0) throw new ArgumentException("Id phai > 0.", nameof(id));
            Name = ValidateName(name);
            Gpa = ValidateGpa(gpa);
        }

        public void Rename(string newName) => Name = ValidateName(newName);
        public void UpdateGpa(double newGpa) => Gpa = ValidateGpa(newGpa);

        private static string ValidateName(string name)
            => string.IsNullOrWhiteSpace(name)
                ? throw new ArgumentException("Ten khong duoc de trong.", nameof(name))
                : name.Trim();

        private static double ValidateGpa(double gpa)
            => gpa is < 0 or > 4
                ? throw new ArgumentOutOfRangeException(nameof(gpa), "GPA phai trong [0, 4].")
                : gpa;
    }
}

