using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDon_DTO
    {
        public string MaHD { get; set; }
        public string TenKH { get; set; }
        public DateTime NgayLap { get; set; }
        public int TongTien { get; set; }

        public string MAND { get; set; }

        public HoaDon_DTO(string maHD, string tenKH, DateTime ngayLap, int tongTien, string mand)
        {
            MaHD = maHD;
            TenKH = tenKH;
            NgayLap = ngayLap;
            TongTien = tongTien;
            MAND = mand;
        }
    }
}
