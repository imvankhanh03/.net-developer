using System;
using System.Collections.Generic;
using System.Text;

namespace bai19
{
    internal class SinhVien
    {
        // thuộc tính 
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public int Tuoi { get; set; }
        public double Diem { get; set; }

        // Constructor 
        public SinhVien (string maSV, string hoTen,int tuoi, double diem)
        {
            MaSV = maSV;
            HoTen = hoTen;
            Tuoi = tuoi;
            Diem = diem;
        }

        // tạo phương thức
        public void HienThiThongTin()
        {
            Console.WriteLine("Ma SV: " + MaSV);
            Console.WriteLine("Ho en SV: " + HoTen);
            Console.WriteLine("Tuoi: " + Tuoi);
            Console.WriteLine("Diem: " + Diem);
        }
    }
}
