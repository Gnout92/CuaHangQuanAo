using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HangHoa_DTO
    {
        public string MASP { get; set; }
        public string TENSP { get; set; }
        public int GIA { get; set; }
        public string MOTA { get; set; }
        public int SL { get; set; }
        public string LOAISP { get; set; }
        public string SIZE { get; set; }

        public HangHoa_DTO() { }

        public HangHoa_DTO(string masp, string tensp, int gia, string mota, int sl, string loaisp, string size)
        {
            MASP = masp;
            TENSP = tensp;
            GIA = gia;
            MOTA = mota;
            SL = sl;
            LOAISP = loaisp;
            SIZE = size;
        }
    }
}


