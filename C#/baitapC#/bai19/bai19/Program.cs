using bai19;
using System;
using System.Collections.Generic;

class Program
{
    static List<SinhVien> danhSach = new List<SinhVien>();

    static void Main(string[] args)
    {
        int luaChon;

        do
        {
            Console.WriteLine("\n===== QUAN LY SINH VIEN =====");
            Console.WriteLine("1. Them sinh vien");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. Tim sinh vien");
            Console.WriteLine("4. Xoa sinh vien");
            Console.WriteLine("0. Thoat");

            Console.Write("Nhap lua chon: ");
            luaChon = int.Parse(Console.ReadLine());

            switch (luaChon)
            {
                case 1:
                    ThemSinhVien();
                    break;

                case 2:
                    HienThiDanhSach();
                    break;

                case 3:
                    TimSinhVien();
                    break;

                case 4:
                    XoaSinhVien();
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

    // Them sinh vien
    static void ThemSinhVien()
    {
        Console.Write("Nhap ma SV: ");
        string maSV = Console.ReadLine();

        Console.Write("Nhap ho ten: ");
        string hoTen = Console.ReadLine();

        Console.Write("Nhap tuoi: ");
        int tuoi = int.Parse(Console.ReadLine());

        Console.Write("Nhap diem: ");
        double diem = double.Parse(Console.ReadLine());

        SinhVien sv = new SinhVien(maSV, hoTen, tuoi, diem);

        danhSach.Add(sv);

        Console.WriteLine("Them sinh vien thanh cong!");
    }

    // Hien thi danh sach
    static void HienThiDanhSach()
    {
        if (danhSach.Count == 0)
        {
            Console.WriteLine("Danh sach trong!");
            return;
        }

        foreach (SinhVien sv in danhSach)
        {
            Console.WriteLine("----------------");
            sv.HienThiThongTin();
        }
    }

    // Tim sinh vien
    static void TimSinhVien()
    {
        Console.Write("Nhap ma SV can tim: ");
        string maSV = Console.ReadLine();

        foreach (SinhVien sv in danhSach)
        {
            if (sv.MaSV == maSV)
            {
                Console.WriteLine("Tim thay sinh vien:");
                sv.HienThiThongTin();
                return;
            }
        }

        Console.WriteLine("Khong tim thay sinh vien!");
    }

    // Xoa sinh vien
    static void XoaSinhVien()
    {
        Console.Write("Nhap ma SV can xoa: ");
        string maSV = Console.ReadLine();

        foreach (SinhVien sv in danhSach)
        {
            if (sv.MaSV == maSV)
            {
                danhSach.Remove(sv);
                Console.WriteLine("Xoa thanh cong!");
                return;
            }
        }

        Console.WriteLine("Khong tim thay sinh vien!");
    }
}