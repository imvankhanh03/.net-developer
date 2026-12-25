using bai24;

BookStore.BookStore store =
    new BookStore.BookStore();

int chon;

do
{
    Console.WriteLine("\n===== BOOKSTORE =====");
    Console.WriteLine("1. Them sach");
    Console.WriteLine("2. Hien thi sach");
    Console.WriteLine("3. Them khach hang");
    Console.WriteLine("4. Mua sach");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon: ");

    if (!int.TryParse(Console.ReadLine(), out chon))
    {
        Console.WriteLine("Vui long nhap so!");
        chon = -1;
        continue;
    }

    switch (chon)
    {
        case 1:
            Console.Write("Ma sach: ");
            string maSach = Console.ReadLine() ?? "";

            Console.Write("Ten sach: ");
            string tenSach = Console.ReadLine() ?? "";

            Console.Write("Gia: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal gia))
                break;

            Console.Write("So luong: ");
            if (!int.TryParse(Console.ReadLine(), out int soLuong))
                break;

            if (string.IsNullOrWhiteSpace(maSach) ||
                string.IsNullOrWhiteSpace(tenSach) ||
                gia <= 0 || soLuong < 0)
            {
                Console.WriteLine("Thong tin khong hop le!");
                break;
            }

            store.ThemSach(
                new Sach(maSach, tenSach, gia, soLuong)
            );
            break;

        case 2:
            store.HienThiSach();
            break;

        case 3:
            Console.Write("Ma khach hang: ");
            string maKH = Console.ReadLine() ?? "";

            Console.Write("Ten khach hang: ");
            string tenKH = Console.ReadLine() ?? "";

            store.ThemKhachHang(
                new KhachHang(maKH, tenKH)
            );
            break;

        case 4:
            Console.Write("Ma don: ");
            string maDon = Console.ReadLine() ?? "";

            Console.Write("Ma khach hang: ");
            string maKhach = Console.ReadLine() ?? "";

            Console.Write("Ma sach: ");
            string ma = Console.ReadLine() ?? "";

            Console.Write("So luong mua: ");
            if (!int.TryParse(Console.ReadLine(), out int sl))
                break;

            store.MuaSach(maDon, maKhach, ma, sl);
            break;

        case 0:
            Console.WriteLine("Hen gap lai!");
            break;

        default:
            Console.WriteLine("Lua chon khong hop le!");
            break;
    }

} while (chon != 0);