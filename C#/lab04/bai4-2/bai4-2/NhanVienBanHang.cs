using System;
using System.Collections.Generic;
using System.Text;

namespace bai4_2
{
    public class NhanVienBanHang : NhanVien
    {
        public int SoLuongBanDuoc { get; set; }

        // Constructor
        public NhanVienBanHang(
            string ten,
            string diaChi,
            int soLuongBanDuoc)
            : base(ten, diaChi)
        {
            SoLuongBanDuoc = soLuongBanDuoc;
        }

        // Tinh luong
        public override decimal TinhLuong()
        {
            return SoLuongBanDuoc * 50000;
        }

        // Hien thi
        public override void HienThi()
        {
            Console.WriteLine("===== NHAN VIEN BAN HANG =====");
            Console.WriteLine("Ten: " + Ten);
            Console.WriteLine("Dia chi: " + DiaChi);
            Console.WriteLine("So luong ban duoc: " + SoLuongBanDuoc);
            Console.WriteLine("Luong: " + TinhLuong().ToString("N0") + " VND");
        }
    }
}
