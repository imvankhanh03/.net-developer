using System;
using System.Collections.Generic;
using System.Text;

namespace bai23
{
    public class CuaHang
    {
        public List<SanPham> DanhSachSanPham { get; set; }
        public List<KhachHang> DanhSachKhachHang { get; set; }
        public List<DonHang> DanhSachDonHang { get; set; }

        public CuaHang()
        {
            DanhSachSanPham = new List<SanPham>();
            DanhSachKhachHang = new List<KhachHang>();
            DanhSachDonHang = new List<DonHang>();
        }

        public void ThemSanPham(SanPham sanPham)
        {
            if (DanhSachSanPham.Any(sp => sp.MaSP == sanPham.MaSP))
            {
                Console.WriteLine("Mã sản phẩm đã tồn tại!");
                return;
            }

            DanhSachSanPham.Add(sanPham);
            Console.WriteLine("Thêm sản phẩm thành công!");
        }

        public void ThemKhachHang(KhachHang khachHang)
        {
            if (DanhSachKhachHang.Any(kh => kh.MaKH == khachHang.MaKH))
            {
                Console.WriteLine("Mã khách hàng đã tồn tại!");
                return;
            }

            DanhSachKhachHang.Add(khachHang);
            Console.WriteLine("Thêm khách hàng thành công!");
        }

        public void HienThiSanPham()
        {
            foreach (var sp in DanhSachSanPham)
            {
                sp.HienThi();
            }
        }

        public SanPham? TimSanPham(string maSP)
        {
            return DanhSachSanPham.FirstOrDefault(sp => sp.MaSP == maSP);
        }

        public KhachHang? TimKhachHang(string maKH)
        {
            return DanhSachKhachHang.FirstOrDefault(kh => kh.MaKH == maKH);
        }

        public void TaoDonHang(string maDon, string maKH)
        {
            KhachHang? khachHang = TimKhachHang(maKH);

            if (khachHang == null)
            {
                Console.WriteLine("Không tìm thấy khách hàng!");
                return;
            }

            if (DanhSachDonHang.Any(dh => dh.MaDonHang == maDon))
            {
                Console.WriteLine("Mã đơn hàng đã tồn tại!");
                return;
            }

            DonHang donHang = new DonHang(maDon, khachHang);

            DanhSachDonHang.Add(donHang);

            Console.WriteLine("Tạo đơn hàng thành công!");
        }

        public DonHang? TimDonHang(string maDon)
        {
            return DanhSachDonHang.FirstOrDefault(dh => dh.MaDonHang == maDon);
        }
    }
}
