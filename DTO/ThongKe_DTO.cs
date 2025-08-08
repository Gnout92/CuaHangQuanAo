using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ThongKe_DTO
    {
        public class ThongKeDoanhThuDTO
        {
            public int MocThoiGian { get; set; } // là Ngày hoặc Tháng
            public int TongTien { get; set; }
        }
        public class SoLuongThongKeDTO
        {
            public int SoLuongKhachHang { get; set; }
            public int SoLuongNguoiDung { get; set; }
            public int SoLuongSanPham { get; set; }
            public int SoLuongHoaDon { get; set; }
        }

    }
}
