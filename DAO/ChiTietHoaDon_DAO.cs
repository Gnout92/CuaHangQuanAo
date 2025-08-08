using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class ChiTietHoaDon_DAO
    {
        public static bool ThemChiTietHD(ChiTietHoaDon_DTO ct)
        {
            SqlConnection conn = DataProvider.MoKetNoi();
            string sql = "INSERT INTO CHITIETHOADON (MAHD, MASP, SOLUONG, DONGIA) VALUES (@MAHD, @MASP, @SL, @DG)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MAHD", ct.MaHD);
            cmd.Parameters.AddWithValue("@MASP", ct.MaSP);
            cmd.Parameters.AddWithValue("@SL", ct.SoLuong);
            cmd.Parameters.AddWithValue("@DG", ct.DonGia);
            bool result = cmd.ExecuteNonQuery() > 0;
            conn.Close();
            return result;
        }
    }
}
