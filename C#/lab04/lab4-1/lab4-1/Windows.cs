using System;
using System.Collections.Generic;
using System.Text;

namespace lab4_1
{
    internal class Windows
    {
        // khai báo các trường
        protected int top;
        protected int left;

        // phương thức khởi tạo
        public Windows(int top, int left)
        {
            this.top = top;
            this.left = left;
        }

        // phương thức virtual vẽ cửa sổ 
        public virtual void DrawWindows()
        {
            Console.WriteLine("Windows: drawing Windows at {0}, {1}", top, left);
        }
    }
}
