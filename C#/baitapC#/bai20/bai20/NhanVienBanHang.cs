using System;
using System.Collections.Generic;
using System.Text;

namespace bai20
{
    class NhanVienBanHang : NhanVien
    {
        public decimal DoanhSo { get; set; }

        public NhanVienBanHang(
            string maNV,
            string hoTen,
            int tuoi,
            decimal luongCoBan,
            decimal doanhSo
        ) : base(maNV, hoTen, tuoi, luongCoBan)
        {
            DoanhSo = doanhSo;
        }

        public override decimal TinhLuong()
        {
            return LuongCoBan + DoanhSo * 0.05m;
        }
    }
}
