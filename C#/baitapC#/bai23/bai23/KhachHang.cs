using System;
using System.Collections.Generic;
using System.Text;

namespace bai23
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string SoDienThoai { get; set; }

        public KhachHang(string maKH, string tenKH, string soDienThoai)
        {
            MaKH = maKH;
            TenKH = tenKH;
            SoDienThoai = soDienThoai;
        }

        public void HienThi()
        {
            Console.WriteLine(
                $"Mã KH: {MaKH} | Tên: {TenKH} | SĐT: {SoDienThoai}"
            );
        }
    }
}
