using System;
using System.Collections.Generic;
using System.Text;

namespace lab4_1
{
    internal class ListBox : Windows
    {
        // khai báo trường mới 
        private string listBoxContents;
        // phương thức khởi tạo
        public ListBox(int top, int left, string contents) : base(top, left)
        {
            listBoxContents = contents;
        }
        // ghi đè phương thức DrawWindow
        public override void DrawWindows()
        {
            base.DrawWindows(); // gọi phương thức lớp cơ sở 
            Console.WriteLine("Writing string to the listbox: {0}", listBoxContents);
        }
    }
}
