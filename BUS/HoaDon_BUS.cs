using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS   
{
   public class HoaDon_BUS
    {
        public static DataTable LayDuLieuInHoaDon(string mahd)
        {
            return HoaDon_DAO.LayDuLieuHoaDon(mahd);
        }

        HoaDon_DAO dal = new HoaDon_DAO();

        public List<HoaDon_DTO> LayTatCaHoaDon()
        {
            return dal.LayTatCaHoaDon();
        }
        public static void LuuHoaDon(HoaDon_DTO hd) => HoaDon_DAO.LuuHoaDon(hd);
        public static void LuuChiTiet(ChiTietHoaDon_DTO ct) => HoaDon_DAO.LuuChiTiet(ct);
    }
}
