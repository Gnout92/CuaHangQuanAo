using DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DTO.ThongKe_DTO;

namespace BUS
{
    public class ThongKe_BUS
    {
        public static List<ThongKeDoanhThuDTO> LayDoanhThuTheoNgay(int thang, int nam) => ThongKe_DAO.LayDoanhThuTheoNgay(thang, nam);
        public static List<ThongKeDoanhThuDTO> LayDoanhThuTheoThang(int nam) => ThongKe_DAO.LayDoanhThuTheoThang(nam);
        public static SoLuongThongKeDTO LaySoLuongTongQuat() => ThongKe_DAO.LaySoLuongTongQuat();

    }
}
