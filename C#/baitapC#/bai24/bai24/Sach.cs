using System;
using System.Collections.Generic;
using System.Text;

namespace bai24
{
    public class Sach
    {
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }

        public Sach(string maSach, string tenSach,
                    decimal gia, int soLuong)
        {
            MaSach = maSach;
            TenSach = tenSach;
            Gia = gia;
            SoLuong = soLuong;
        }

        public void HienThi()
        {
            Console.WriteLine(
                $"{MaSach} | {TenSach} | {Gia:N0}đ | Kho: {SoLuong}"
            );
        }
    }
}
