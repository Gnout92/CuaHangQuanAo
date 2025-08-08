    using BUS;
    using DTO;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

    namespace GUI
    {
        public partial class uc_StaffOder : UserControl
        {
            private DataTable gioHang = new DataTable();
        int diemDaDung = 0;  // Số điểm khách dùng trong hóa đơn
        int diemHienTai = 0; // Số điểm đang có 

        public uc_StaffOder()
            {
                InitializeComponent();
           
            }     

            private void uc_StaffOder_Load(object sender, EventArgs e)
            {
                cboLoaiKH.Items.Add("Vãng lai");
                cboLoaiKH.Items.Add("Thân thiết");
                cboLoaiKH.SelectedIndex = 0;
                txtMaKH.Visible = false;
                ptbCheck.Visible = false;
                lbDiemTL.Visible = false;
                lbMaKH.Visible = false; 

                lbPhanTram.Visible = false; 
            txtDiemTichLuy.Visible = false;
            btnDung.Visible = false;
        
                dgvHangHoa.DataSource = HangHoa_BUS.LayTatCaSP();

                // Cấu trúc bảng giỏ hàng
                gioHang.Columns.Add("MASP");
                gioHang.Columns.Add("TENSP");
                gioHang.Columns.Add("GIA", typeof(int));
                gioHang.Columns.Add("SOLUONGMUA", typeof(int));
                gioHang.PrimaryKey = new DataColumn[] { gioHang.Columns["MASP"] };

                dgvGioHang.DataSource = gioHang;
           

        }
        
            private void btnThem_Click(object sender, EventArgs e)
            {
                string masp = txtMaSP.Text.Trim();
                if (!int.TryParse(nudSoLuong.Value.ToString(), out int soLuong)) return;

                var sp = HangHoa_BUS.TimSanPham(masp);
                if (sp == null || sp.SL < soLuong)
                {
                    MessageBox.Show("Không đủ số lượng tồn kho hoặc sản phẩm không tồn tại.");
                    return;
                }

                // Kiểm tra trùng
                DataRow row = gioHang.Rows.Find(masp);
                if (row != null)
                    row["SOLUONGMUA"] = Convert.ToInt32(row["SOLUONGMUA"]) + soLuong;
                else
                    gioHang.Rows.Add(masp, sp.TENSP, sp.GIA, soLuong);

                CapNhatTongTien();
            }
            private void CapNhatTongTien()
            {
                int tongTam = 0;
                foreach (DataRow row in gioHang.Rows)
                    tongTam += Convert.ToInt32(row["GIA"]) * Convert.ToInt32(row["SOLUONGMUA"]);

                int giam = 0;
                if (cboLoaiKH.SelectedItem.ToString() == "Thân thiết")
                {
                    if (int.TryParse(txtMaGG.Text, out int phanTram) && phanTram >= 0 && phanTram <= 100)
                        giam = tongTam * phanTram / 100;
                }

                // Tiền được giảm bằng điểm
                int tienGiamBangDiem = diemDaDung * 1000;
                if (tienGiamBangDiem > (tongTam - giam))
                {
                    tienGiamBangDiem = tongTam - giam;
                    diemDaDung = tienGiamBangDiem / 1000;
                }

                int tongGiam = giam + tienGiamBangDiem;
                int tongTT = tongTam - tongGiam;

                lbTamTinh.Text = tongTam.ToString("N0") + " VNĐ";
                lbTongGiam.Text = tongGiam.ToString("N0") + " VNĐ";
                lbTongTT.Text = tongTT.ToString("N0") + " VNĐ";
            }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (gioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenKH = cboLoaiKH.SelectedItem.ToString() == "Thân thiết"
                ? txtMaKH.Text.Trim()
                : "Vãng lai";

            DateTime now = DateTime.Now;
            int tongTien = int.Parse(lbTongTT.Text.Replace(" VNĐ", "").Replace(",", ""));
            string mahd = "HD" + now.Ticks;

            string mand = NguoiDung_BUS.LayMaND(Session_DTO.Username);
            HoaDon_DTO hoaDon = new HoaDon_DTO(mahd, tenKH, now, tongTien, mand);
            HoaDon_BUS.LuuHoaDon(hoaDon);

            // Lưu chi tiết hóa đơn và cập nhật tồn kho
            foreach (DataRow row in gioHang.Rows)
            {
                string masp = row["MASP"].ToString();
                int sl = Convert.ToInt32(row["SOLUONGMUA"]);
                int dongia = Convert.ToInt32(row["GIA"]);

                ChiTietHoaDon_DTO ct = new ChiTietHoaDon_DTO(mahd, masp, sl, dongia);
                HoaDon_BUS.LuuChiTiet(ct);
                HangHoa_BUS.CapNhatSoLuongSauBan(masp, sl);
            }

            // Cập nhật điểm tích lũy
            if (cboLoaiKH.SelectedItem.ToString() == "Thân thiết" && !string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                int diemMoi = 0;
                if (string.IsNullOrWhiteSpace(txtMaGG.Text) || txtMaGG.Text == "0")
                {
                    diemMoi = tongTien / 100000;
                }

                int diemConLai = diemHienTai - diemDaDung + diemMoi;
                KhachHang_BUS.CapNhatDiemTichLuy(txtMaKH.Text, diemConLai);
            }
           
             //In hóa đơn 
            DialogResult rs = MessageBox.Show("Bạn có muốn xuất hóa đơn không?", "In hóa đơn", MessageBoxButtons.YesNo);
                 if (rs == DialogResult.Yes)
                 {
                    uc_Bill uc = new uc_Bill(mahd);
                      Form parentForm = this.FindForm();
                 if (parentForm is frm_MainStaff mainForm)
                    {
                      mainForm.LoadUserControl(uc);
                    }
                 }


            gioHang.Rows.Clear();
            dgvHangHoa.DataSource = HangHoa_BUS.LayTatCaSP();
            diemDaDung = 0;
            txtDiemTichLuy.Text = "0";
            lbThongBao.Text = "";
            CapNhatTongTien();
        }


        private void cboLoaiKH_SelectedIndexChanged(object sender, EventArgs e)
            {
                bool thanThiet = cboLoaiKH.SelectedItem.ToString() == "Thân thiết";
                txtMaGG.Visible = thanThiet;
                txtMaKH.Visible = thanThiet;
                txtMaKH.Enabled = thanThiet;
                ptbCheck.Visible = thanThiet;
                txtDiemTichLuy.Visible = thanThiet;
                btnDung.Visible = thanThiet;
                lbMaKH.Visible = thanThiet;
                lbDiemTL.Visible = thanThiet;
            lbPhanTram.Visible = thanThiet;

                
        }

            private void dgvHangHoa_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    txtMaSP.Text = dgvHangHoa.Rows[e.RowIndex].Cells[0].Value?.ToString();
                }
            }

        private void txtMaGG_TextChanged(object sender, EventArgs e)
        {
            CapNhatTongTien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow != null)
            {
                string masp = dgvGioHang.CurrentRow.Cells["MASP"].Value.ToString();

                // Tìm dòng và xóa
                DataRow row = gioHang.Rows.Find(masp);
                if (row != null)
                {
                    gioHang.Rows.Remove(row);
                    CapNhatTongTien();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa trong giỏ hàng.");
            }
        }

        private void ptbCheck_Click(object sender, EventArgs e)
        {
            string sdt = txtMaKH.Text.Trim(); // 

            var khach = KhachHang_BUS.TimKhachHangTheoSDT(sdt);

            if (khach != null)
            {
                lbThongBao.Text = "Tìm thấy khách hàng ";
                txtMaKH.Text = khach.MaKH;
                diemHienTai = khach.DiemTichLuy;
                txtDiemTichLuy.Text = diemHienTai.ToString();
            }
            else
            {
                lbThongBao.Text = "Không tìm thấy khách hàng ";
                txtMaKH.Text = "";
                txtDiemTichLuy.Text = "0";
                diemHienTai = 0;
            }

           
        }

        
        private void btnDung_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDiemTichLuy.Text, out int diemNhap) && diemNhap >= 0)
            {
                diemDaDung = diemNhap > diemHienTai ? diemHienTai : diemNhap;
                CapNhatTongTien();
            }
            else
            {
                MessageBox.Show("Điểm tích lũy không hợp lệ.");
                txtDiemTichLuy.Text = "0";
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {

        }
    }
    }
