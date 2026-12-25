using System;
using System.Collections.Generic;
using System.Text;

namespace bai23
{
    public class ChiTietDonHang
    {
        public SanPham SanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        public ChiTietDonHang(SanPham sanPham, int soLuong)
        {
            SanPham = sanPham;
            SoLuong = soLuong;
            DonGia = sanPham.Gia;
        }

        public decimal ThanhTien()
        {
            return SoLuong * DonGia;
        }
    }
}
