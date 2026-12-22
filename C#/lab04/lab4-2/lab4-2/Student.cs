using System;
using System.Collections.Generic;
using System.Text;

namespace lab4_2
{
    abstract class Student
    {
        protected string name;
        protected int year;

        // phương thức khởi tạo
        public Student(string name, int year)
        {
            this.name = name;
            this.year = year;
        }

        // phương thức hiển thị
        public void Display()
        {
            Console.WriteLine("Name: {0}", name);
            Console.WriteLine("Year: {0}", year);
        }

        // phương thức tính điểm trung bình
        public abstract double Average();
    }
}
