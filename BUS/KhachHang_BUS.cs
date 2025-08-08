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
    public class KhachHang_BUS
    {
        public static void CapNhatDiemTichLuy(string maKH, int diemMoi)
        {
            KhachHang_DAO.CapNhatDiemTichLuy(maKH, diemMoi);
        }

        public static bool ThemKhachHang(KhachHang_DTO kh)
        {
            if (string.IsNullOrEmpty(kh.MaKH) || string.IsNullOrEmpty(kh.HoTen))                 
            {
                return false; // Dữ liệu không hợp lệ
            }
            return KhachHang_DAO.ThemKhachHang(kh);
        }
        public static DataTable TimKhachHang(string truong, string tuKhoa)
        {
            return KhachHang_DAO.TimKhachHang(truong, tuKhoa);
        }

        public static DataTable LayTatCaKhachHang()
        {
            return KhachHang_DAO.LayTatCaKhachHang();
        }

        public static bool CapNhatKhachHang(KhachHang_DTO kh)
        {
            return KhachHang_DAO.CapNhatKhachHang(kh);
        }

        public static KhachHang_DTO TimKhachHangTheoSDT(string sdt)
        {
            return KhachHang_DAO.TimKhachHangTheoSDT(sdt);
        }

        public static bool XoaKhachHang(string maKH)
        {
            return KhachHang_DAO.XoaKhachHang(maKH);
        }
    }
}
