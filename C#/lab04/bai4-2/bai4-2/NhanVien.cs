using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_2
{
    public abstract class NhanVien
    {
        // Thuộc tính
        public string Ten { get; set; }
        public string DiaChi { get; set; }

        // Constructor
        public NhanVien(string ten, string diaChi)
        {
            Ten = ten;
            DiaChi = diaChi;
        }

        // Phương thức trừu tượng tính lương
        public abstract decimal TinhLuong();

        // Phương thức trừu tượng hiển thị
        public abstract void HienThi();
    }
}
