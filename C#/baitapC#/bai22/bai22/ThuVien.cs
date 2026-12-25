using System;
using System.Collections.Generic;
using System.Text;

namespace bai22
{
    class ThuVien
    {
        public List<Sach> DanhSachSach { get; set; }

        public List<DocGia> DanhSachDocGia { get; set; }

        public ThuVien()
        {
            DanhSachSach = new List<Sach>();
            DanhSachDocGia = new List<DocGia>();
        }

        // Them sach
        public void ThemSach(Sach sach)
        {
            DanhSachSach.Add(sach);
            Console.WriteLine("Them sach thanh cong!");
        }

        // Them doc gia
        public void ThemDocGia(DocGia docGia)
        {
            DanhSachDocGia.Add(docGia);
            Console.WriteLine("Them doc gia thanh cong!");
        }

        // Tim sach
        public Sach TimSach(string maSach)
        {
            return DanhSachSach.Find(s => s.MaSach == maSach);
        }

        // Tim doc gia
        public DocGia TimDocGia(string maDocGia)
        {
            return DanhSachDocGia.Find(d => d.MaDocGia == maDocGia);
        }

        // Hien thi sach
        public void HienThiSach()
        {
            foreach (Sach sach in DanhSachSach)
            {
                Console.WriteLine("----------------");
                sach.HienThiThongTin();
            }
        }

        // Hien thi doc gia
        public void HienThiDocGia()
        {
            foreach (DocGia docGia in DanhSachDocGia)
            {
                Console.WriteLine("----------------");
                docGia.HienThiThongTin();
            }
        }

        // Muon sach
        public void MuonSach(string maDocGia, string maSach)
        {
            DocGia docGia = TimDocGia(maDocGia);
            Sach sach = TimSach(maSach);

            if (docGia == null || sach == null)
            {
                Console.WriteLine("Khong tim thay thong tin!");
                return;
            }

            if (!sach.TrangThai)
            {
                Console.WriteLine("Sach da duoc muon!");
                return;
            }

            sach.MuonSach();
            docGia.MuonSach(sach);

            Console.WriteLine("Muon sach thanh cong!");
        }

        // Tra sach
        public void TraSach(string maDocGia, string maSach)
        {
            DocGia docGia = TimDocGia(maDocGia);

            if (docGia == null)
            {
                Console.WriteLine("Khong tim thay doc gia!");
                return;
            }

            Sach sach = docGia.DanhSachSachMuon.Find(s => s.MaSach == maSach);

            if (sach == null)
            {
                Console.WriteLine("Doc gia khong muon sach nay!");
                return;
            }

            sach.TraSach();
            docGia.TraSach(sach);

            Console.WriteLine("Tra sach thanh cong!");
        }
    }
}
