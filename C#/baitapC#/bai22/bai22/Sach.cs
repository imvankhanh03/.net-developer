using System;
using System.Collections.Generic;
using System.Text;

namespace bai22
{
    class Sach
    {
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public string TacGia { get; set; }
        public int NamXuatBan { get; set; }

        public bool TrangThai { get; private set; }

        // Constructor
        public Sach(
            string maSach,
            string tenSach,
            string tacGia,
            int namXuatBan)
        {
            MaSach = maSach;
            TenSach = tenSach;
            TacGia = tacGia;
            NamXuatBan = namXuatBan;

            TrangThai = true;
        }

        // Muon sach
        public void MuonSach()
        {
            TrangThai = false;
        }

        // Tra sach
        public void TraSach()
        {
            TrangThai = true;
        }

        // Hien thi thong tin
        public void HienThiThongTin()
        {
            Console.WriteLine("Ma sach: " + MaSach);
            Console.WriteLine("Ten sach: " + TenSach);
            Console.WriteLine("Tac gia: " + TacGia);
            Console.WriteLine("Nam xuat ban: " + NamXuatBan);

            Console.WriteLine(
                TrangThai ? "Trang thai: Con sach" : "Trang thai: Da muon"
            );
        }
    }
}
