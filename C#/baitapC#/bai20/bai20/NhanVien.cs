using System;
using System.Collections.Generic;
using System.Text;

namespace bai20
{
    class NhanVien
    {
        // Thuoc tinh
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public int Tuoi { get; set; }
        public decimal LuongCoBan { get; set; }

        // Constructor
        public NhanVien(string maNV, string hoTen, int tuoi, decimal luongCoBan)
        {
            MaNV = maNV;
            HoTen = hoTen;
            Tuoi = tuoi;
            LuongCoBan = luongCoBan;
        }

        // Phuong thuc tinh luong
        public virtual decimal TinhLuong()
        {
            return LuongCoBan;
        }

        // Hien thi thong tin
        public virtual void HienThiThongTin()
        {
            Console.WriteLine("Ma NV: " + MaNV);
            Console.WriteLine("Ho ten: " + HoTen);
            Console.WriteLine("Tuoi: " + Tuoi);
            Console.WriteLine("Luong: " + TinhLuong());
        }
    }
}
