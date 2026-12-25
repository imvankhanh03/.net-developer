using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_2
{
    public class CongNhan : NhanVien
    {
        public int SoLuongSanPham { get; set; }

        // Constructor
        public CongNhan(
            string ten,
            string diaChi,
            int soLuongSanPham)
            : base(ten, diaChi)
        {
            SoLuongSanPham = soLuongSanPham;
        }

        // Tinh luong
        public override decimal TinhLuong()
        {
            return SoLuongSanPham * 30000;
        }

        // Hien thi
        public override void HienThi()
        {
            Console.WriteLine("===== CONG NHAN =====");
            Console.WriteLine("Ten: " + Ten);
            Console.WriteLine("Dia chi: " + DiaChi);
            Console.WriteLine("So luong san pham: " + SoLuongSanPham);
            Console.WriteLine("Luong: " + TinhLuong().ToString("N0") + " VND");
        }
    }
}
