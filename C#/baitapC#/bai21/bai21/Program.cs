using bai21;
using System;
using System.Collections.Generic;

class Program
{
    static List<TaiKhoanNganHang> danhSach = new List<TaiKhoanNganHang>();

    static void Main(string[] args)
    {
        // Tao tai khoan mau
        danhSach.Add(new TaiKhoanNganHang("TK01", "Nguyen Van A", 5000000));
        danhSach.Add(new TaiKhoanNganHang("TK02", "Tran Van B", 3000000));

        int luaChon;

        do
        {
            Console.WriteLine("\n===== QUAN LY NGAN HANG =====");
            Console.WriteLine("1. Tao tai khoan");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. Nap tien");
            Console.WriteLine("4. Rut tien");
            Console.WriteLine("5. Chuyen tien");
            Console.WriteLine("6. Kiem tra so du");
            Console.WriteLine("0. Thoat");

            Console.Write("Nhap lua chon: ");
            luaChon = int.Parse(Console.ReadLine());

            switch (luaChon)
            {
                case 1:
                    TaoTaiKhoan();
                    break;

                case 2:
                    HienThiDanhSach();
                    break;

                case 3:
                    NapTien();
                    break;

                case 4:
                    RutTien();
                    break;

                case 5:
                    ChuyenTien();
                    break;

                case 6:
                    KiemTraSoDu();
                    break;

                case 0:
                    Console.WriteLine("Ket thuc chuong trinh!");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }

        } while (luaChon != 0);
    }

    // Tim tai khoan
    static TaiKhoanNganHang TimTaiKhoan(string soTaiKhoan)
    {
        foreach (TaiKhoanNganHang tk in danhSach)
        {
            if (tk.SoTaiKhoan == soTaiKhoan)
            {
                return tk;
            }
        }

        return null;
    }

    // Tao tai khoan
    static void TaoTaiKhoan()
    {
        Console.Write("Nhap so tai khoan: ");
        string soTK = Console.ReadLine();

        if (TimTaiKhoan(soTK) != null)
        {
            Console.WriteLine("So tai khoan da ton tai!");
            return;
        }

        Console.Write("Nhap chu tai khoan: ");
        string ten = Console.ReadLine();

        TaiKhoanNganHang tk = new TaiKhoanNganHang(soTK, ten, 0);

        danhSach.Add(tk);

        Console.WriteLine("Tao tai khoan thanh cong!");
    }

    // Hien thi danh sach
    static void HienThiDanhSach()
    {
        foreach (TaiKhoanNganHang tk in danhSach)
        {
            Console.WriteLine("--------------------");
            tk.HienThiThongTin();
        }
    }

    // Nap tien
    static void NapTien()
    {
        Console.Write("Nhap so tai khoan: ");
        string soTK = Console.ReadLine();

        TaiKhoanNganHang tk = TimTaiKhoan(soTK);

        if (tk == null)
        {
            Console.WriteLine("Khong tim thay tai khoan!");
            return;
        }

        Console.Write("Nhap so tien nap: ");
        decimal soTien = decimal.Parse(Console.ReadLine());

        tk.NapTien(soTien);
    }

    // Rut tien
    static void RutTien()
    {
        Console.Write("Nhap so tai khoan: ");
        string soTK = Console.ReadLine();

        TaiKhoanNganHang tk = TimTaiKhoan(soTK);

        if (tk == null)
        {
            Console.WriteLine("Khong tim thay tai khoan!");
            return;
        }

        Console.Write("Nhap so tien rut: ");
        decimal soTien = decimal.Parse(Console.ReadLine());

        tk.RutTien(soTien);
    }

    // Chuyen tien
    static void ChuyenTien()
    {
        Console.Write("Nhap tai khoan chuyen: ");
        string soTKChuyen = Console.ReadLine();

        TaiKhoanNganHang tkChuyen = TimTaiKhoan(soTKChuyen);

        if (tkChuyen == null)
        {
            Console.WriteLine("Khong tim thay tai khoan chuyen!");
            return;
        }

        Console.Write("Nhap tai khoan nhan: ");
        string soTKNhan = Console.ReadLine();

        TaiKhoanNganHang tkNhan = TimTaiKhoan(soTKNhan);

        Console.Write("Nhap so tien chuyen: ");
        decimal soTien = decimal.Parse(Console.ReadLine());

        tkChuyen.ChuyenTien(tkNhan, soTien);
    }

    // Kiem tra so du
    static void KiemTraSoDu()
    {
        Console.Write("Nhap so tai khoan: ");
        string soTK = Console.ReadLine();

        TaiKhoanNganHang tk = TimTaiKhoan(soTK);

        if (tk == null)
        {
            Console.WriteLine("Khong tim thay tai khoan!");
            return;
        }

        tk.KiemTraSoDu();
    }
}