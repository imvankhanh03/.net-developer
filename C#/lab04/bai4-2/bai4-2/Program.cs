using bai4_2;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Tạo nhân viên bán hàng
NhanVienBanHang nv1 = new NhanVienBanHang(
    "Nguyen Van Nam",
    "Ha Noi",
    20
);

// Tạo công nhân
CongNhan cn1 = new CongNhan(
    "Tran Van An",
    "Hai Phong",
    30
);

// Hiển thị nhân viên
nv1.HienThi();

Console.WriteLine();

cn1.HienThi();

Console.WriteLine();

// Tính tổng lương
decimal tongLuong = nv1.TinhLuong() + cn1.TinhLuong();

Console.WriteLine("Tong luong: " + tongLuong.ToString("N0") + " VND");
    