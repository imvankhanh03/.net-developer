using System;
using System.Collections.Generic;
using System.Text;

namespace lab4_1
{
    internal class Button : Windows
    {
        // phương thức khởi tạo
        public Button(int top, int left) : base(top, left) // gọi constructor lớp cơ sở 
        {
        }
        // ghi đè phương thức 
        public override void DrawWindows()
        {
            Console.WriteLine("Drawing at a button at {0}, {1}\n", top, left);
        }
    }
}
