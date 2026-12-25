using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_4
{
    public class Student : Person
    {
        public string Program { get; set; }

        public Student(
            string name,
            string phone,
            string email,
            string program)
            : base(name, phone, email)
        {
            Program = program;
        }

        public override string ToString()
        {
            return base.ToString() + $" - Program: {Program}";
        }
    }
}
