using System;
using System.Collections.Generic;
using System.Text;

namespace bai24
{
    public class BookStore
    {
        public List<Sach> DanhSachSach { get; set; }
        public List<KhachHang> DanhSachKhachHang { get; set; }
        public List<DonHang> DanhSachDonHang { get; set; }

        public BookStore()
        {
            DanhSachSach = new List<Sach>();
            DanhSachKhachHang = new List<KhachHang>();
            DanhSachDonHang = new List<DonHang>();
        }

        public void ThemSach(Sach sach)
        {
            DanhSachSach.Add(sach);
            Console.WriteLine("Them sach thanh cong!");
        }

        public void HienThiSach()
        {
            foreach (Sach sach in DanhSachSach)
            {
                sach.HienThi();
            }
        }

        public Sach? TimSach(string maSach)
        {
            return DanhSachSach.FirstOrDefault(
                s => s.MaSach == maSach
            );
        }

        public void ThemKhachHang(KhachHang khachHang)
        {
            DanhSachKhachHang.Add(khachHang);
            Console.WriteLine("Them khach hang thanh cong!");
        }

        public void MuaSach(
            string maDon,
            string maKH,
            string maSach,
            int soLuong)
        {
            Sach? sach = TimSach(maSach);

            KhachHang? khachHang = DanhSachKhachHang
                .FirstOrDefault(kh => kh.MaKH == maKH);

            if (sach == null || khachHang == null)
            {
                Console.WriteLine("Khong tim thay sach hoac khach hang!");
                return;
            }

            if (soLuong <= 0 || soLuong > sach.SoLuong)
            {
                Console.WriteLine("So luong sach khong hop le!");
                return;
            }

            sach.SoLuong -= soLuong;

            DonHang don = new DonHang(
                maDon, khachHang, sach, soLuong
            );

            DanhSachDonHang.Add(don);

            Console.WriteLine("Mua sach thanh cong!");

            don.InHoaDon();
        }

        internal class BookStore
        {
            internal void HienThiSach()
            {
                throw new NotImplementedException();
            }

            internal void MuaSach(string maDon, string maKhach, string ma, int sl)
            {
                throw new NotImplementedException();
            }

            internal void ThemKhachHang(KhachHang khachHang)
            {
                throw new NotImplementedException();
            }

            internal void ThemSach(Sach sach)
            {
                throw new NotImplementedException();
            }
        }
    }
}
