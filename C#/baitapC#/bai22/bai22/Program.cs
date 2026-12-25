using bai22;

class Program
{
    static void Main(string[] args)
    {
        ThuVien thuVien = new ThuVien();

        // Tao du lieu mau
        thuVien.ThemSach(
            new Sach("S01", "C#", "Nguyen Van A", 2025)
        );

        thuVien.ThemSach(
            new Sach("S02", "SQL Server", "Tran Van B", 2024)
        );

        thuVien.ThemDocGia(
            new DocGia("DG01", "Nguyen Van C")
        );

        int luaChon;

        do
        {
            Console.WriteLine("\n===== QUAN LY THU VIEN =====");
            Console.WriteLine("1. Hien thi sach");
            Console.WriteLine("2. Hien thi doc gia");
            Console.WriteLine("3. Them sach");
            Console.WriteLine("4. Them doc gia");
            Console.WriteLine("5. Muon sach");
            Console.WriteLine("6. Tra sach");
            Console.WriteLine("7. Tim sach");
            Console.WriteLine("0. Thoat");

            Console.Write("Nhap lua chon: ");
            luaChon = int.Parse(Console.ReadLine());

            switch (luaChon)
            {
                case 1:
                    thuVien.HienThiSach();
                    break;

                case 2:
                    thuVien.HienThiDocGia();
                    break;

                case 3:
                    ThemSach(thuVien);
                    break;

                case 4:
                    ThemDocGia(thuVien);
                    break;

                case 5:
                    Console.Write("Nhap ma doc gia: ");
                    string maDG = Console.ReadLine();

                    Console.Write("Nhap ma sach: ");
                    string maSach = Console.ReadLine();

                    thuVien.MuonSach(maDG, maSach);
                    break;

                case 6:
                    Console.Write("Nhap ma doc gia: ");
                    string maDocGia = Console.ReadLine();

                    Console.Write("Nhap ma sach: ");
                    string maSachTra = Console.ReadLine();

                    thuVien.TraSach(maDocGia, maSachTra);
                    break;

                case 7:
                    Console.Write("Nhap ma sach can tim: ");
                    string maTim = Console.ReadLine();

                    Sach sach = thuVien.TimSach(maTim);

                    if (sach != null)
                        sach.HienThiThongTin();
                    else
                        Console.WriteLine("Khong tim thay sach!");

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

    static void ThemSach(ThuVien thuVien)
    {
        Console.Write("Ma sach: ");
        string ma = Console.ReadLine();

        Console.Write("Ten sach: ");
        string ten = Console.ReadLine();

        Console.Write("Tac gia: ");
        string tacGia = Console.ReadLine();

        Console.Write("Nam xuat ban: ");
        int nam = int.Parse(Console.ReadLine());

        thuVien.ThemSach(new Sach(ma, ten, tacGia, nam));
    }

    static void ThemDocGia(ThuVien thuVien)
    {
        Console.Write("Ma doc gia: ");
        string ma = Console.ReadLine();

        Console.Write("Ho ten: ");
        string ten = Console.ReadLine();

        thuVien.ThemDocGia(new DocGia(ma, ten));
    }
}