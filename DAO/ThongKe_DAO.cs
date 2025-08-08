using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DTO.ThongKe_DTO;

namespace DAO
{
    public class ThongKe_DAO
    {
       
            public static List<ThongKeDoanhThuDTO> LayDoanhThuTheoNgay(int thang, int nam)
            {
                List<ThongKeDoanhThuDTO> list = new List<ThongKeDoanhThuDTO>();
                using (SqlConnection conn = DataProvider.MoKetNoi())
                {
                    string sql = $@"
                    SELECT DAY(NGAYLAP) AS Ngay, SUM(TONGTIEN) AS TongTien
                    FROM HOADON
                    WHERE MONTH(NGAYLAP) = {thang} AND YEAR(NGAYLAP) = {nam}
                    GROUP BY DAY(NGAYLAP)
                    ORDER BY Ngay";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new ThongKeDoanhThuDTO
                        {
                            MocThoiGian = reader.GetInt32(0),
                            TongTien = reader.GetInt32(1)
                        });
                    }
                    conn.Close();
                }
                return list;
            }

            public static List<ThongKeDoanhThuDTO> LayDoanhThuTheoThang(int nam)
            {
                List<ThongKeDoanhThuDTO> list = new List<ThongKeDoanhThuDTO>();
                using (SqlConnection conn = DataProvider.MoKetNoi())
                {
                    string sql = $@"
                    SELECT MONTH(NGAYLAP) AS Thang, SUM(TONGTIEN) AS TongTien
                    FROM HOADON
                    WHERE YEAR(NGAYLAP) = {nam}
                    GROUP BY MONTH(NGAYLAP)
                    ORDER BY Thang";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new ThongKeDoanhThuDTO
                        {
                            MocThoiGian = reader.GetInt32(0),
                            TongTien = reader.GetInt32(1)
                        });
                    }
                    conn.Close();
                }
                return list;
            }

        public static SoLuongThongKeDTO LaySoLuongTongQuat()
        {
            var dto = new SoLuongThongKeDTO();
            using (SqlConnection conn = DataProvider.MoKetNoi())
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM KHACHHANG", conn);
                dto.SoLuongKhachHang = (int)cmd.ExecuteScalar();

                cmd.CommandText = "SELECT COUNT(*) FROM NGUOIDUNG";
                dto.SoLuongNguoiDung = (int)cmd.ExecuteScalar();

                cmd.CommandText = "SELECT COUNT(*) FROM SANPHAM";
                dto.SoLuongSanPham = (int)cmd.ExecuteScalar();

                cmd.CommandText = "SELECT COUNT(*) FROM HOADON";
                dto.SoLuongHoaDon = (int)cmd.ExecuteScalar();

                conn.Close();
            }
            return dto;
        }

    }
}
