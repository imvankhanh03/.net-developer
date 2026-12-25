using System;
using System.Collections.Generic;
using System.Text;

namespace bai24
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }

        public KhachHang(string maKH, string tenKH)
        {
            MaKH = maKH;
            TenKH = tenKH;
        }
    }
}
