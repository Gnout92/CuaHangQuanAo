using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NguoiDung_DTO
    {
        public string MaND { get; set; }
        public string TenND { get; set; }
        public DateTime? NgaySinh { get; set; } // Có thể null
        public string GioiTinh { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }
        public string Username { get; set; }
        public string Pass { get; set; }
        public bool QTV { get; set; }     // Quản trị viên: true/false
        public bool TTND { get; set; }    // Trạng thái người dùng  
        public string Mail { get; set; }


        public NguoiDung_DTO() { }

        
    }
}
