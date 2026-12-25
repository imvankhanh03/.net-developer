using System;
using System.Collections.Generic;
using System.Text;

namespace bai22
{
    class DocGia
    {
        public string MaDocGia { get; set; }
        public string HoTen { get; set; }

        public List<Sach> DanhSachSachMuon { get; set; }

        // Constructor
        public DocGia(string maDocGia, string hoTen)
        {
            MaDocGia = maDocGia;
            HoTen = hoTen;

            DanhSachSachMuon = new List<Sach>();
        }

        // Muon sach
        public void MuonSach(Sach sach)
        {
            DanhSachSachMuon.Add(sach);
        }

        // Tra sach
        public void TraSach(Sach sach)
        {
            DanhSachSachMuon.Remove(sach);
        }

        // Hien thi thong tin
        public void HienThiThongTin()
        {
            Console.WriteLine("Ma doc gia: " + MaDocGia);
            Console.WriteLine("Ho ten: " + HoTen);

            Console.WriteLine("Danh sach sach dang muon:");

            foreach (Sach sach in DanhSachSachMuon)
            {
                Console.WriteLine("- " + sach.TenSach);
            }
        }
    }
}
