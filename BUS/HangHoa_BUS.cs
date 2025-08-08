using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class HangHoa_BUS
    {
        int diemDaDung = 0;  // Số điểm khách dùng trong hóa đơn
        int diemHienTai = 0; // Số điểm đang có của khách hàng

        public static bool ThemSanPham(HangHoa_DTO sp, out string message)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(sp.MASP) || string.IsNullOrWhiteSpace(sp.TENSP)
                || sp.GIA <= 0 || sp.SL < 0 || string.IsNullOrWhiteSpace(sp.LOAISP))
            {
                message = "Vui lòng nhập đầy đủ thông tin bắt buộc (MASP, TENSP, GIA, SL, LOAISP).";
                return false;
            }

            bool result = HangHoa_DAO.ThemSanPham(sp);
            message = result ? "Thêm sản phẩm thành công!" : "Thêm sản phẩm thất bại!";
            return result;
        }
        public static HangHoa_DTO LaySanPhamTheoMa(string ma) => HangHoa_DAO.LaySanPhamTheoMa(ma);
        public static void CapNhatSoLuongSauBan(string ma, int sl) => HangHoa_DAO.CapNhatSoLuong(ma, sl);
        public static DataTable LayTatCaSanPham()
        {
            return HangHoa_DAO.LayTatCaSanPham();
        }
        public static HangHoa_DTO TimSanPham(string maSP)
        {
            return HangHoa_DAO.LaySanPhamTheoMa(maSP);
        }
        public static List<HangHoa_DTO> LayTatCaSP() => HangHoa_DAO.LayDanhSachSanPham();

       
        public static bool LuuSanPham(HangHoa_DTO sp)
        {
            return HangHoa_DAO.CapNhatSanPham(sp);
        }
    }
}
