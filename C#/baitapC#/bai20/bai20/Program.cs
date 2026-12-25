using bai20;
using System;
using System.Collections.Generic;

class Program
{
    static List<NhanVien> danhSach = new List<NhanVien>();

    static void Main(string[] args)
    {
        int luaChon;

        do
        {
            Console.WriteLine("\n===== QUAN LY NHAN VIEN =====");
            Console.WriteLine("1. Them nhan vien");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. Tim nhan vien");
            Console.WriteLine("4. Xoa nhan vien");
            Console.WriteLine("0. Thoat");

            Console.Write("Nhap lua chon: ");
            luaChon = int.Parse(Console.ReadLine());

            switch (luaChon)
            {
                case 1:
                    ThemNhanVien();
                    break;

                case 2:
                    HienThiDanhSach();
                    break;

                case 3:
                    TimNhanVien();
                    break;

                case 4:
                    XoaNhanVien();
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

    // Them nhan vien
    static void ThemNhanVien()
    {
        Console.WriteLine("1. Nhan vien van phong");
        Console.WriteLine("2. Nhan vien ban hang");

        Console.Write("Chon loai nhan vien: ");
        int loai = int.Parse(Console.ReadLine());

        Console.Write("Nhap ma NV: ");
        string maNV = Console.ReadLine();

        Console.Write("Nhap ho ten: ");
        string hoTen = Console.ReadLine();

        Console.Write("Nhap tuoi: ");
        int tuoi = int.Parse(Console.ReadLine());

        Console.Write("Nhap luong co ban: ");
        decimal luong = decimal.Parse(Console.ReadLine());

        if (loai == 1)
        {
            Console.Write("Nhap phu cap: ");
            decimal phuCap = decimal.Parse(Console.ReadLine());

            NhanVien nv = new NhanVienVanPhong(
                maNV, hoTen, tuoi, luong, phuCap
            );

            danhSach.Add(nv);
        }
        else if (loai == 2)
        {
            Console.Write("Nhap doanh so: ");
            decimal doanhSo = decimal.Parse(Console.ReadLine());

            NhanVien nv = new NhanVienBanHang(
                maNV, hoTen, tuoi, luong, doanhSo
            );

            danhSach.Add(nv);
        }
        else
        {
            Console.WriteLine("Loai nhan vien khong hop le!");
            return;
        }

        Console.WriteLine("Them nhan vien thanh cong!");
    }

    // Hien thi danh sach
    static void HienThiDanhSach()
    {
        if (danhSach.Count == 0)
        {
            Console.WriteLine("Danh sach trong!");
            return;
        }

        foreach (NhanVien nv in danhSach)
        {
            Console.WriteLine("--------------------");
            nv.HienThiThongTin();
        }
    }

    // Tim nhan vien
    static void TimNhanVien()
    {
        Console.Write("Nhap ma NV can tim: ");
        string maNV = Console.ReadLine();

        foreach (NhanVien nv in danhSach)
        {
            if (nv.MaNV == maNV)
            {
                Console.WriteLine("Tim thay nhan vien:");
                nv.HienThiThongTin();
                return;
            }
        }

        Console.WriteLine("Khong tim thay nhan vien!");
    }

    // Xoa nhan vien
    static void XoaNhanVien()
    {
        Console.Write("Nhap ma NV can xoa: ");
        string maNV = Console.ReadLine();

        for (int i = 0; i < danhSach.Count; i++)
        {
            if (danhSach[i].MaNV == maNV)
            {
                danhSach.RemoveAt(i);
                Console.WriteLine("Xoa thanh cong!");
                return;
            }
        }

        Console.WriteLine("Khong tim thay nhan vien!");
    }
}