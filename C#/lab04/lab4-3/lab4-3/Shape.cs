using System;
using System.Collections.Generic;
using System.Text;

namespace lab4_3
{
    abstract class Shape
    {
        protected float radius, length, width;
        // khai báo các phương thức trừu tượng
        public abstract float Area(); // tính diện tích
        public abstract float Circumference(); // tính chu vi
    }
}
