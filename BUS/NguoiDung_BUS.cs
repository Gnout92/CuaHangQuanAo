using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class NguoiDung_BUS
    {
       
        public static NguoiDung_DTO LayThongTinNguoiDung(string username)
        {
            return NguoiDung_DAO.LayNguoiDungTheoUsername(username);
        }

        public static string LayTenND(string username)
        {
            return NguoiDung_DAO.LayTenNguoiDungTuUsername(username);
        }

        public static string LayMaND(string username)
        {
            return NguoiDung_DAO.LayMaND(username);
        }
        public static DataTable DangNhap(string username, string password)
        {

            return NguoiDung_DAO.KiemTraDangNhap(username, password);
        }
        public static bool ThemNguoiDung(NguoiDung_DTO nd)
        {
            return NguoiDung_DAO.ThemNguoiDung(nd);
        }
        public static bool CapNhatNguoiDung(NguoiDung_DTO nd) => NguoiDung_DAO.CapNhatNguoiDung(nd);

        public static List<NguoiDung_DTO> LayTatCa()
        {
            return NguoiDung_DAO.LayDanhSachNguoiDung();
        }

        public static bool XoaNguoiDung(string maND)
        {
            return NguoiDung_DAO.XoaNguoiDung(maND);
        }
        public static bool KiemTraMailHopLe(string maND, string mail)
        {
            var ds = NguoiDung_DAO.TimNguoiDungTheoMa(maND);
            return ds != null && ds.Mail == mail;
        }
        public static string HashPassword(string plainPassword)
        {
            return NguoiDung_DAO.HashPassword(plainPassword);
        }
        public static bool DoiMatKhau(string maND, string newPass)
        {
            return NguoiDung_DAO.CapNhatMatKhau(maND, newPass);
        }

        public static bool KiemTraTrungMaND(string maND)
        {
            SqlConnection conn = DataProvider.MoKetNoi();
            bool exists = NguoiDung_DAO.KiemTraTrungMaND(maND, conn);
            conn.Close();
            return exists;
        }

        public static bool KiemTraTrungUsername(string username)
        {
            SqlConnection conn = DataProvider.MoKetNoi();
            bool exists = NguoiDung_DAO.KiemTraTrungUsername(username, conn);
            conn.Close();
            return exists;
        }
        public static bool KiemTraTrungMail(string mail)
        {
            SqlConnection conn = DataProvider.MoKetNoi();
            bool exists = NguoiDung_DAO.KiemTraTrungMail(mail, conn);
            conn.Close();
            return exists;
        }





    }
}
