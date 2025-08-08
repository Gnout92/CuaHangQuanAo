using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class KhachHang_DTO
    {
        public string MaKH { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public int DiemTichLuy { get; set; }
        public KhachHang_DTO(string maKH, string hoTen, string soDienThoai, string email)
        {
            MaKH = maKH;
            HoTen = hoTen;
            SoDienThoai = soDienThoai;
            Email = email;
            DiemTichLuy = 0; // mặc định
        }
        public KhachHang_DTO(string maKH, string hoTen, string soDienThoai, string email, int diemTichLuy)
        {
            MaKH = maKH;
            HoTen = hoTen;
            SoDienThoai = soDienThoai;
            Email = email;
            DiemTichLuy = diemTichLuy;
        }
        public KhachHang_DTO() { }
    }
}
