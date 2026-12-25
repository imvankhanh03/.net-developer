using System;
using System.Collections.Generic;
using System.Text;

namespace bai24
{
    public class DonHang
    {
        public string MaDon { get; set; }
        public KhachHang KhachHang { get; set; }
        public Sach Sach { get; set; }
        public int SoLuongMua { get; set; }

        public DonHang(string maDon, KhachHang khachHang,
                       Sach sach, int soLuongMua)
        {
            MaDon = maDon;
            KhachHang = khachHang;
            Sach = sach;
            SoLuongMua = soLuongMua;
        }

        public decimal TinhTien()
        {
            return Sach.Gia * SoLuongMua;
        }

        public void InHoaDon()
        {
            Console.WriteLine("\n===== HOA DON =====");
            Console.WriteLine($"Ma don: {MaDon}");
            Console.WriteLine($"Khach hang: {KhachHang.TenKH}");
            Console.WriteLine($"Sach: {Sach.TenSach}");
            Console.WriteLine($"So luong: {SoLuongMua}");
            Console.WriteLine($"Tong tien: {TinhTien():N0}đ");
        }
    }
}
