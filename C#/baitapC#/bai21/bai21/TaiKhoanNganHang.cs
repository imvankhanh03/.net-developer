using System;
using System.Collections.Generic;
using System.Text;

namespace bai21
{
    class TaiKhoanNganHang
    {
        // Thuoc tinh
        public string SoTaiKhoan { get; set; }
        public string ChuTaiKhoan { get; set; }

        private decimal soDu;

        public decimal SoDu
        {
            get { return soDu; }
        }

        // Constructor
        public TaiKhoanNganHang(string soTaiKhoan, string chuTaiKhoan, decimal soDuBanDau)
        {
            SoTaiKhoan = soTaiKhoan;
            ChuTaiKhoan = chuTaiKhoan;

            if (soDuBanDau >= 0)
            {
                soDu = soDuBanDau;
            }
            else
            {
                soDu = 0;
            }
        }

        // Nap tien
        public void NapTien(decimal soTien)
        {
            if (soTien <= 0)
            {
                Console.WriteLine("So tien nap phai lon hon 0!");
                return;
            }

            soDu += soTien;

            Console.WriteLine("Nap tien thanh cong!");
        }

        // Rut tien
        public void RutTien(decimal soTien)
        {
            if (soTien <= 0)
            {
                Console.WriteLine("So tien rut phai lon hon 0!");
                return;
            }

            if (soTien > soDu)
            {
                Console.WriteLine("So du khong du!");
                return;
            }

            soDu -= soTien;

            Console.WriteLine("Rut tien thanh cong!");
        }

        // Chuyen tien
        public void ChuyenTien(TaiKhoanNganHang taiKhoanNhan, decimal soTien)
        {
            if (taiKhoanNhan == null)
            {
                Console.WriteLine("Tai khoan nhan khong ton tai!");
                return;
            }

            if (taiKhoanNhan == this)
            {
                Console.WriteLine("Khong the chuyen tien cho chinh minh!");
                return;
            }

            if (soTien <= 0 || soTien > soDu)
            {
                Console.WriteLine("So tien chuyen khong hop le!");
                return;
            }

            soDu -= soTien;
            taiKhoanNhan.soDu += soTien;

            Console.WriteLine("Chuyen tien thanh cong!");
        }

        // Kiem tra so du
        public void KiemTraSoDu()
        {
            Console.WriteLine("So du hien tai: " + soDu);
        }

        // Hien thi thong tin
        public void HienThiThongTin()
        {
            Console.WriteLine("So tai khoan: " + SoTaiKhoan);
            Console.WriteLine("Chu tai khoan: " + ChuTaiKhoan);
            Console.WriteLine("So du: " + SoDu);
        }
    }
}
