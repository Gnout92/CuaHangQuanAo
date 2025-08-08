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
    public class HangHoa_DAO
    {
        public static bool KiemTraTrungMaSP(string masp, SqlConnection conn)
        {
            string sql = "SELECT COUNT(*) FROM SANPHAM   WHERE MASP = @MASP";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MASP", masp);
            return (int)cmd.ExecuteScalar() > 0;
        }

        public static void CapNhatSoLuong(string masp, int sl)
        {
            string query = $"UPDATE SANPHAM SET SL = SL - {sl} WHERE MASP = '{masp}'";
            SqlCommand cmd = new SqlCommand(query, DataProvider.MoKetNoi());
            cmd.ExecuteNonQuery();
        }
        public static bool ThemSanPham(HangHoa_DTO sp)
        {
            try
            {
                SqlConnection conn = DataProvider.MoKetNoi();

                if (KiemTraTrungMaSP(sp.MASP, conn))
                {
                    conn.Close();
                    return false;
                }

                string query = "INSERT INTO SANPHAM (MASP, TENSP, GIA, MOTA, SL, LOAISP, SIZE) " +
                           "VALUES (@MASP, @TENSP, @GIA, @MOTA, @SL, @LOAISP, @SIZE)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MASP", sp.MASP);
                cmd.Parameters.AddWithValue("@TENSP", sp.TENSP);
                cmd.Parameters.AddWithValue("@GIA", sp.GIA);
                cmd.Parameters.AddWithValue("@MOTA", (object)sp.MOTA ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SL", sp.SL);
                cmd.Parameters.AddWithValue("@LOAISP", sp.LOAISP);
                cmd.Parameters.AddWithValue("@SIZE", (object)sp.SIZE ?? DBNull.Value);

                bool result = cmd.ExecuteNonQuery() > 0;
                conn.Close();
                return result;
            }
            catch
            {
                return false;
            }
        }
        public static DataTable TimKiemSanPham(string maSP)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = $"SELECT * FROM SANPHAM WHERE MASP = '{maSP}'";
                return DataProvider.TruyVanLayDuLieu(query, conn);
            }
        }
       
        public static int LayGiaTheoMaSP(string maSP)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = $"SELECT GIA FROM SANPHAM WHERE MASP = '{maSP}'";
                DataTable dt = DataProvider.TruyVanLayDuLieu(query, conn);
                return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["GIA"]) : 0;
            }
        }
        public static HangHoa_DTO LaySanPhamTheoMa(string maSP)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = "SELECT * FROM SANPHAM WHERE MASP = @MaSP";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new HangHoa_DTO
                    {
                        MASP = reader["MASP"].ToString(),
                        TENSP = reader["TENSP"].ToString(),
                        GIA = Convert.ToInt32(reader["GIA"]),
                        MOTA = reader["MOTA"].ToString(),
                        SL = Convert.ToInt32(reader["SL"]),
                        LOAISP = reader["LOAISP"].ToString(),
                        SIZE = reader["SIZE"].ToString()
                    };
                }

                return null;
            }
        }

        public static bool CapNhatSanPham(HangHoa_DTO sp)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = @"UPDATE SANPHAM SET TENSP = @TenSP, GIA = @Gia, MOTA = @MoTa, SL = @SL, LOAISP = @LoaiSP, SIZE = @Size WHERE MASP = @MaSP";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenSP", sp.TENSP);
                cmd.Parameters.AddWithValue("@Gia", sp.GIA);
                cmd.Parameters.AddWithValue("@MoTa", sp.MOTA);
                cmd.Parameters.AddWithValue("@SL", sp.SL);
                cmd.Parameters.AddWithValue("@LoaiSP", sp.LOAISP);
                cmd.Parameters.AddWithValue("@Size", sp.SIZE);
                cmd.Parameters.AddWithValue("@MaSP", sp.MASP);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static DataTable LayTatCaSanPham()
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = "SELECT * FROM SANPHAM";
                return DataProvider.TruyVanLayDuLieu(query, conn);
            }
        }
      
        public static List<HangHoa_DTO> LayDanhSachSanPham()
        {
            using (var conn = DataProvider.MoKetNoi())
            {
                var dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM SANPHAM", conn);
                return (from DataRow row in dt.Rows
                        select new HangHoa_DTO
                        {
                            MASP = row["MASP"].ToString(),
                            TENSP = row["TENSP"].ToString(),
                            GIA = Convert.ToInt32(row["GIA"]),
                            MOTA = row["MOTA"].ToString(),
                            SL = Convert.ToInt32(row["SL"]),
                            LOAISP = row["LOAISP"].ToString(),
                            SIZE = row["SIZE"].ToString()
                        }).ToList();
            }
        }
        
    }
}


