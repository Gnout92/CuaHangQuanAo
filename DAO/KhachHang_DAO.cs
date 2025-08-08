using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class KhachHang_DAO
    {
        public static void CapNhatDiemTichLuy(string maKH, int diemMoi)
        {
            string sql = $"UPDATE KHACHHANG SET DIEMTICHLUY = {diemMoi} WHERE MAKH = '{maKH}'";

            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                DataProvider.TruyVanKhongLayDuLieu(sql, conn);
            }
        }
        public static bool ThemKhachHang(KhachHang_DTO kh)
        {
            try
            {
                using (SqlConnection conn = DataProvider.MoKetNoi())
                {
                    string sql = "INSERT INTO KHACHHANG (MAKH, HOTEN, SODIENTHOAI, EMAIL, DIEMTICHLUY) " +
                                 "VALUES (@MAKH, @HOTEN, @SODIENTHOAI, @EMAIL, @DIEMTICHLUY)";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@MAKH", kh.MaKH);
                    cmd.Parameters.AddWithValue("@HOTEN", kh.HoTen);
                    cmd.Parameters.AddWithValue("@SODIENTHOAI", kh.SoDienThoai); 
                    cmd.Parameters.AddWithValue("@EMAIL", kh.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DIEMTICHLUY", kh.DiemTichLuy);

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
            catch (Exception ex)
            {
                
                return false;
            }
        }

        public static DataTable TimKhachHang(string truong, string tuKhoa)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string field = "MAKH";
                if (truong == "Tên KH") field = "HOTEN";
                else if (truong == "SĐT") field = "SDT";

                string query = $"SELECT * FROM KHACHHANG WHERE {field} LIKE @TuKhoa";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static DataTable LayTatCaKhachHang()
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = "SELECT * FROM KHACHHANG";
                return DataProvider.TruyVanLayDuLieu(query, conn);
            }
        }
        public static bool CapNhatKhachHang(KhachHang_DTO kh)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = "UPDATE KHACHHANG SET HOTEN=@HOTEN, SDT=@SDT, EMAIL=@EMAIL, DIEMTICHLUY=@DIEMTICHLUY WHERE MAKH=@MAKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@HOTEN", kh.HoTen);
                cmd.Parameters.AddWithValue("@SDT", kh.SoDienThoai);
                cmd.Parameters.AddWithValue("@EMAIL", kh.Email);
                cmd.Parameters.AddWithValue("@DIEMTICHLUY", kh.DiemTichLuy);
                cmd.Parameters.AddWithValue("@MAKH", kh.MaKH);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static KhachHang_DTO TimKhachHangTheoSDT(string sdt)
        {
            string query = $"SELECT * FROM KHACHHANG WHERE SODIENTHOAI = '{sdt}'";

            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                DataTable dt = DataProvider.TruyVanLayDuLieu(query, conn);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    return new KhachHang_DTO(
                        row["MAKH"].ToString(),
                        row["HOTEN"].ToString(),
                        row["SODIENTHOAI"].ToString(),
                        row["EMAIL"].ToString(),
                        Convert.ToInt32(row["DIEMTICHLUY"])  
                    );
                }
            }

            return null;
        }

        public static bool XoaKhachHang(string maKH)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = "DELETE FROM KHACHHANG WHERE MAKH=@MAKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MAKH", maKH);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
