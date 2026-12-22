using System;
using System.Collections.Generic;
using System.Text;

namespace lab4_3
{
    internal class Rectangle : Shape
    {
        // phương thức nhập liệu
        public void InputData()
        {
            Console.Write("Nhap chieu dai: ");
            length = int.Parse(Console.ReadLine());
            Console.Write("Nhap chieu rong: ");
            width = int.Parse(Console.ReadLine());
        }
        // ghi đè phương thức tính diện tích
        public override float Area()
        {
            return width * length;
        }
        // ghi đè phương thức tính chu vi
        public override float Circumference()
        {
            return 2 * width * length;
        }
    }
}
