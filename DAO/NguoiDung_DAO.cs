using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data.Common;
using System.Security.Cryptography;

namespace DAO
{
    public class NguoiDung_DAO
    {
    

        public static string LayTenNguoiDungTuUsername(string username)
        {
            string sql = $"SELECT TENND FROM NGUOIDUNG WHERE USERNAME = '{username}'";
            SqlConnection con = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, con);
            con.Close();
            return dt.Rows.Count > 0 ? dt.Rows[0]["TENND"].ToString() : "";
        }

        public static string LayMaND(string username)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = "SELECT MAND FROM NGUOIDUNG WHERE USERNAME = @user";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);
                return cmd.ExecuteScalar()?.ToString();
            }
        }
        public static DataTable KiemTraDangNhap(string username, string password)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string hashedPassword = NguoiDung_DAO.HashPassword(password);
                string query = "SELECT * FROM NGUOIDUNG WHERE USERNAME = @username AND PASS = @password AND TTND = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password); // Đã mã hóa MD5 trong DB

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static bool KiemTraTrungMaND(string mand, SqlConnection conn)
        {
            string sql = "SELECT COUNT(*) FROM NGUOIDUNG WHERE MAND = @MAND";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MAND", mand);
            return (int)cmd.ExecuteScalar() > 0;
        }
        public static bool KiemTraTrungMail(string mail, SqlConnection conn)
        {
            string query = "SELECT COUNT(*) FROM NGUOIDUNG WHERE MAIL = @mail";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@mail", mail);
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }

        public static bool KiemTraTrungUsername(string username, SqlConnection conn)
        {
            string sql = "SELECT COUNT(*) FROM NGUOIDUNG WHERE USERNAME = @USERNAME";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@USERNAME", username);
            return (int)cmd.ExecuteScalar() > 0;
        }
        public static string HashPassword(string password)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Chuyển sang dạng chuỗi hex dễ lưu trữ và so sánh
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2")); // viết hoa (x2 nếu muốn thường)
                }
                return sb.ToString();
            }
        }

        public static bool ThemNguoiDung(NguoiDung_DTO nd)
        {
            try
            {
                SqlConnection conn = DataProvider.MoKetNoi();

                if (KiemTraTrungMaND(nd.MaND, conn) ||
                    KiemTraTrungUsername(nd.Username, conn)|| KiemTraTrungMail(nd.Mail, conn))
                {
                    conn.Close();
                    return false;
                }

                string hashedPassword = NguoiDung_DAO.HashPassword("matkhau123");

                string sql = @"INSERT INTO NGUOIDUNG 
               (MAND, TENND, NGSINH, GIOITINH, SDT, DIACHI, USERNAME, PASS, MAIL, QTV) 
               VALUES 
               (@MAND, @TENND, @NGSINH, @GIOITINH, @SDT, @DIACHI, @USERNAME, @PASS, @MAIL, @QTV)";


                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MAND", nd.MaND);
                cmd.Parameters.AddWithValue("@TENND", nd.TenND);
                cmd.Parameters.AddWithValue("@NGSINH", (object)nd.NgaySinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GIOITINH", nd.GioiTinh);
                cmd.Parameters.AddWithValue("@SDT", nd.SDT);
                cmd.Parameters.AddWithValue("@DIACHI", (object)nd.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@USERNAME", nd.Username);
                cmd.Parameters.AddWithValue("@PASS", hashedPassword);
                cmd.Parameters.AddWithValue("@MAIL", nd.Mail);
                cmd.Parameters.AddWithValue("@QTV", nd.QTV);


                bool result = cmd.ExecuteNonQuery() > 0;
                conn.Close();
                return result;
            }
            catch
            {
                return false;
            }
        }


        public static bool CapNhatNguoiDung(NguoiDung_DTO nd)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = @"UPDATE NGUOIDUNG SET TENND=@TenND, NGSINH=@NgSinh, GIOITINH=@GT, SDT=@SDT, 
                            DIACHI=@DC, USERNAME=@User, MAIL=@Mail WHERE MAND=@MaND";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenND", nd.TenND);
                cmd.Parameters.AddWithValue("@NgSinh", nd.NgaySinh);
                cmd.Parameters.AddWithValue("@GT", nd.GioiTinh);
                cmd.Parameters.AddWithValue("@SDT", nd.SDT);
                cmd.Parameters.AddWithValue("@DC", nd.DiaChi);
                cmd.Parameters.AddWithValue("@User", nd.Username);
                cmd.Parameters.AddWithValue("@Mail", nd.Mail);
                cmd.Parameters.AddWithValue("@MaND", nd.MaND);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static List<NguoiDung_DTO> LayDanhSachNguoiDung()
        {
            List<NguoiDung_DTO> ds = new List<NguoiDung_DTO>();
            string sql = "SELECT MAND, TENND, NGSINH, GIOITINH, SDT, DIACHI, USERNAME, MAIL FROM NGUOIDUNG";

            SqlConnection conn = DataProvider.MoKetNoi();
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                NguoiDung_DTO nd = new NguoiDung_DTO
                {
                    MaND = reader["MAND"].ToString(),
                    TenND = reader["TENND"].ToString(),
                    NgaySinh = Convert.ToDateTime(reader["NGSINH"]),
                    GioiTinh = reader["GIOITINH"].ToString(),
                    SDT = reader["SDT"].ToString(),
                    DiaChi = reader["DIACHI"].ToString(),
                    Username = reader["USERNAME"].ToString(),
                    Mail = reader["MAIL"].ToString(),
                    
                };
                ds.Add(nd);
            }

            reader.Close();
            conn.Close();
            return ds;
        }

        public static bool XoaNguoiDung(string maND)
        {
            string sql = $"DELETE FROM NGUOIDUNG WHERE MAND = @maND";
            SqlConnection conn = DataProvider.MoKetNoi();
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@maND", maND);

            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }
        public static NguoiDung_DTO TimNguoiDungTheoMa(string maND)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = "SELECT * FROM NGUOIDUNG WHERE USERNAME = @USERNAME";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@USERNAME", maND);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new NguoiDung_DTO
                    {
                        MaND = reader["USERNAME"].ToString(),
                        Mail = reader["MAIL"].ToString()
                    };
                }
                return null;
            }
        }
        public static bool CapNhatMatKhau(string username, string newPass)
        {
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                string query = "UPDATE NGUOIDUNG SET PASS = @NewPass WHERE USERNAME = @USERNAME";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NewPass", newPass);
                cmd.Parameters.AddWithValue("@USERNAME", username);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static NguoiDung_DTO LayNguoiDungTheoUsername(string username)
        {
            string sql = $"SELECT * FROM NGUOIDUNG WHERE Username = '{username}'";
            DataTable dt = DataProvider.TruyVanLayDuLieu(sql);
            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new NguoiDung_DTO
            {
                MaND = row["MaND"].ToString(),
                TenND = row["TenND"].ToString()
            };
        }

    }
}
