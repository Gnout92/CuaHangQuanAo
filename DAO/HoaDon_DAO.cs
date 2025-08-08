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
    public class HoaDon_DAO
    {
        public static DataTable LayDuLieuHoaDon(string mahd)
        {
            SqlConnection conn = DataProvider.MoKetNoi();
            string sql = $@"
            SELECT hd.MAHD, hd.TENKH, hd.NGAYLAP, hd.TONGTIEN,
                   nd.TENND AS TENNHANVIEN,
                   sp.TENSP, cthd.SOLUONG, cthd.DONGIA, cthd.THANHTIEN
            FROM HOADON hd
            JOIN CHITIETHOADON cthd ON hd.MAHD = cthd.MAHD
            JOIN NGUOIDUNG nd ON hd.MAND = nd.MAND
            JOIN SANPHAM sp ON cthd.MASP = sp.MASP
            WHERE hd.MAHD = '{mahd}'";

            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, conn);
            conn.Close();
            return dt;
        }
        public List<HoaDon_DTO> LayTatCaHoaDon()
        {
            List<HoaDon_DTO> danhSach = new List<HoaDon_DTO>();
            string query = "SELECT * FROM HOADON";
            SqlConnection conn = DataProvider.MoKetNoi();

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string maHD = reader["MAHD"].ToString();
                string tenKH = reader["TENKH"].ToString();
                DateTime ngayLap = Convert.ToDateTime(reader["NGAYLAP"]);
                int tongTien = Convert.ToInt32(reader["TONGTIEN"]);
                string mand = reader["MAND"]?.ToString();

                HoaDon_DTO hoaDon = new HoaDon_DTO(maHD, tenKH, ngayLap, tongTien, mand);
                danhSach.Add(hoaDon);
            }

            reader.Close();
            conn.Close();

            return danhSach;
        }
        public static void LuuHoaDon(HoaDon_DTO hd)
        {
            string query = "INSERT INTO HOADON (MAHD, TENKH, NGAYLAP, TONGTIEN, MAND) VALUES (@MAHD, @TENKH, @NGAYLAP, @TONGTIEN, @MAND)";
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MAHD", hd.MaHD);
                cmd.Parameters.AddWithValue("@TENKH", hd.TenKH);
                cmd.Parameters.AddWithValue("@NGAYLAP", hd.NgayLap);
                cmd.Parameters.AddWithValue("@TONGTIEN", hd.TongTien);
                cmd.Parameters.AddWithValue("@MAND", hd.MAND);
                cmd.ExecuteNonQuery();
            }
        }
        public static void LuuChiTiet(ChiTietHoaDon_DTO ct)
        {
            string query = "INSERT INTO CHITIETHOADON (MAHD, MASP, SOLUONG, DONGIA) VALUES (@MAHD, @MASP, @SL, @DG)";
            SqlConnection conn = DataProvider.MoKetNoi();
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MAHD", ct.MaHD);
            cmd.Parameters.AddWithValue("@MASP", ct.MaSP);
            cmd.Parameters.AddWithValue("@SL", ct.SoLuong);
            cmd.Parameters.AddWithValue("@DG", ct.DonGia);
            cmd.ExecuteNonQuery();
        }
    } 
}
