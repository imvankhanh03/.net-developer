using System;
using System.Collections.Generic;
using System.Text;

namespace bai23
{
    public class DonHang
    {
        public string MaDonHang { get; set; }
        public KhachHang KhachHang { get; set; }

        public List<ChiTietDonHang> ChiTiet { get; set; }

        public DonHang(string maDonHang, KhachHang khachHang)
        {
            MaDonHang = maDonHang;
            KhachHang = khachHang;
            ChiTiet = new List<ChiTietDonHang>();
        }

        public bool ThemSanPham(SanPham sanPham, int soLuong)
        {
            if (!sanPham.BanHang(soLuong))
            {
                return false;
            }

            ChiTiet.Add(new ChiTietDonHang(sanPham, soLuong));

            return true;
        }

        public decimal TinhTongTien()
        {
            decimal tongTien = 0;

            foreach (var item in ChiTiet)
            {
                tongTien += item.ThanhTien();
            }

            return tongTien;
        }

        public void InHoaDon()
        {
            Console.WriteLine("\n========== HOA DON ==========");
            Console.WriteLine($"Mã đơn: {MaDonHang}");
            Console.WriteLine($"Khách hàng: {KhachHang.TenKH}");

            foreach (var item in ChiTiet)
            {
                Console.WriteLine(
                    $"{item.SanPham.TenSP} | " +
                    $"{item.SoLuong} x {item.DonGia:N0}đ = " +
                    $"{item.ThanhTien():N0}đ"
                );
            }

            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Tổng tiền: {TinhTongTien():N0}đ");
            Console.WriteLine("=============================");
        }
    }
}
