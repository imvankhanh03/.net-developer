using bai23;

CuaHang cuaHang = new CuaHang();

int luaChon;

do
{
    Console.WriteLine("\n===== QUAN LY CUA HANG =====");
    Console.WriteLine("1. Them san pham");
    Console.WriteLine("2. Hien thi san pham");
    Console.WriteLine("3. Them khach hang");
    Console.WriteLine("4. Tao don hang");
    Console.WriteLine("5. Them san pham vao don");
    Console.WriteLine("6. In hoa don");
    Console.WriteLine("0. Thoat");
    Console.Write("Nhap lua chon: ");

    bool hopLe = int.TryParse(Console.ReadLine(), out luaChon);

    if (!hopLe)
    {
        Console.WriteLine("Vui long nhap so!");
        luaChon = -1;
        continue;
    }

    switch (luaChon)
    {
        case 1:
            Console.Write("Ma san pham: ");
            string maSP = Console.ReadLine() ?? "";

            Console.Write("Ten san pham: ");
            string tenSP = Console.ReadLine() ?? "";

            Console.Write("Gia: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal gia))
            {
                Console.WriteLine("Gia khong hop le!");
                break;
            }

            Console.Write("So luong ton: ");
            if (!int.TryParse(Console.ReadLine(), out int ton))
            {
                Console.WriteLine("So luong khong hop le!");
                break;
            }

            if (gia <= 0 || ton < 0)
            {
                Console.WriteLine("Gia phai lon hon 0 va ton kho khong am!");
                break;
            }

            cuaHang.ThemSanPham(
                new SanPham(maSP, tenSP, gia, ton)
            );
            break;

        case 2:
            cuaHang.HienThiSanPham();
            break;

        case 3:
            Console.Write("Ma khach hang: ");
            string maKH = Console.ReadLine() ?? "";

            Console.Write("Ten khach hang: ");
            string tenKH = Console.ReadLine() ?? "";

            Console.Write("So dien thoai: ");
            string sdt = Console.ReadLine() ?? "";

            cuaHang.ThemKhachHang(
                new KhachHang(maKH, tenKH, sdt)
            );
            break;

        case 4:
            Console.Write("Ma don hang: ");
            string maDon = Console.ReadLine() ?? "";

            Console.Write("Ma khach hang: ");
            string maKhach = Console.ReadLine() ?? "";

            cuaHang.TaoDonHang(maDon, maKhach);
            break;

        case 5:
            Console.Write("Ma don hang: ");
            string maDonThem = Console.ReadLine() ?? "";

            Console.Write("Ma san pham: ");
            string maSanPham = Console.ReadLine() ?? "";

            Console.Write("So luong mua: ");
            if (!int.TryParse(Console.ReadLine(), out int soLuong))
            {
                Console.WriteLine("So luong khong hop le!");
                break;
            }

            DonHang? donHang = cuaHang.TimDonHang(maDonThem);
            SanPham? sanPham = cuaHang.TimSanPham(maSanPham);

            if (donHang == null || sanPham == null)
            {
                Console.WriteLine("Khong tim thay don hang hoac san pham!");
                break;
            }

            if (donHang.ThemSanPham(sanPham, soLuong))
            {
                Console.WriteLine("Them san pham vao don thanh cong!");
            }
            else
            {
                Console.WriteLine("Khong du hang hoac so luong khong hop le!");
            }
            break;

        case 6:
            Console.Write("Ma don hang: ");
            string maDonIn = Console.ReadLine() ?? "";

            DonHang? don = cuaHang.TimDonHang(maDonIn);

            if (don == null)
            {
                Console.WriteLine("Khong tim thay don hang!");
            }
            else
            {
                don.InHoaDon();
            }
            break;

        case 0:
            Console.WriteLine("Tam biet!");
            break;

        default:
            Console.WriteLine("Lua chon khong hop le!");
            break;
    }

} while (luaChon != 0);