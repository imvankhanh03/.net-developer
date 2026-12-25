using System;
using System.Collections.Generic;
using System.Text;

namespace bai23
{
    public class SanPham
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal Gia { get; set; }

        private int soLuongTon;

        public int SoLuongTon
        {
            get { return soLuongTon; }
        }

        public SanPham(string maSP, string tenSP, decimal gia, int soLuongTon)
        {
            MaSP = maSP;
            TenSP = tenSP;
            Gia = gia;
            this.soLuongTon = soLuongTon;
        }

        public bool BanHang(int soLuong)
        {
            if (soLuong <= 0 || soLuong > soLuongTon)
            {
                return false;
            }

            soLuongTon -= soLuong;
            return true;
        }

        public void HienThi()
        {
            Console.WriteLine(
                $"Mã: {MaSP} | Tên: {TenSP} | Giá: {Gia:N0}đ | Tồn: {SoLuongTon}"
            );
        }
    }
}
