using System;
using System.Collections.Generic;
using System.Text;

namespace bai20
{
    class NhanVienVanPhong : NhanVien
    {
        public decimal PhuCap { get; set; }

        public NhanVienVanPhong(
            string maNV,
            string hoTen,
            int tuoi,
            decimal luongCoBan,
            decimal phuCap
        ) : base(maNV, hoTen, tuoi, luongCoBan)
        {
            PhuCap = phuCap;
        }

        public override decimal TinhLuong()
        {
            return LuongCoBan + PhuCap;
        }
    }
}
