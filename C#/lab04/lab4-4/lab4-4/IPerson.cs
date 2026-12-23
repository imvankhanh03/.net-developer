using System;
using System.Collections.Generic;
using System.Text;

namespace lab4_4
{
    internal interface IPerson
    {
        // phương thức insert
        void Insert(object obj);
        // phương thức xoá 
        void Delete(object obj);
        // phương thức sửa 
        void Update(object obj);
        // phương thức hiển thị
        void Display(object obj);
    }
}
