using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class uc_StaffUpdateProduct : UserControl
    {
        public uc_StaffUpdateProduct()
        {
            InitializeComponent();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            var maSP = txtMaSP.Text.Trim();
            var sp = HangHoa_BUS.TimSanPham(maSP);
            if (sp != null)
            {
                txtTenSP.Text = sp.TENSP;
                txtGia.Text = sp.GIA.ToString();
                txtMoTa.Text = sp.MOTA;
                txtSL.Text = sp.SL.ToString();
                txtLoaiSP.Text = sp.LOAISP;
                txtKichCo.Text = sp.SIZE;
            }
            else
            {
                MessageBox.Show("Không tìm thấy sản phẩm.");
            }
        }

        private void uc_StaffUpdateProduct_Load(object sender, EventArgs e)
        {
      
            dgvHangHoa.AutoGenerateColumns = false;
            dgvHangHoa.DataSource = HangHoa_BUS.LayTatCaSanPham();

            dgvHangHoa.Columns.Clear(); // Xóa cột cũ nếu có

            dgvHangHoa.Columns.Add(new DataGridViewTextBoxColumn { Name = "MASP", DataPropertyName = "MASP", HeaderText = "Mã SP" });
            dgvHangHoa.Columns.Add(new DataGridViewTextBoxColumn { Name = "TENSP", DataPropertyName = "TENSP", HeaderText = "Tên SP" });
            dgvHangHoa.Columns.Add(new DataGridViewTextBoxColumn { Name = "GIA", DataPropertyName = "GIA", HeaderText = "Giá" });
            dgvHangHoa.Columns.Add(new DataGridViewTextBoxColumn { Name = "MOTA", DataPropertyName = "MOTA", HeaderText = "Mô tả" });
            dgvHangHoa.Columns.Add(new DataGridViewTextBoxColumn { Name = "SL", DataPropertyName = "SL", HeaderText = "Số lượng" });
            dgvHangHoa.Columns.Add(new DataGridViewTextBoxColumn { Name = "LOAISP", DataPropertyName = "LOAISP", HeaderText = "Loại SP" });
            dgvHangHoa.Columns.Add(new DataGridViewTextBoxColumn { Name = "SIZE", DataPropertyName = "SIZE", HeaderText = "Kích cỡ" });

            dgvHangHoa.CellClick += dgvHangHoa_CellClick;
        }

        private void txtGiaSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra các ô bắt buộc không được để trống
            if (string.IsNullOrWhiteSpace(txtMaSP.Text) ||
                string.IsNullOrWhiteSpace(txtTenSP.Text) ||
                string.IsNullOrWhiteSpace(txtGia.Text) ||
                string.IsNullOrWhiteSpace(txtSL.Text) ||
                string.IsNullOrWhiteSpace(txtLoaiSP.Text) ||
                string.IsNullOrWhiteSpace(txtKichCo.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các ô bắt buộc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra định dạng số cho giá và số lượng
            if (!int.TryParse(txtGia.Text, out int gia))
            {
                MessageBox.Show("Giá phải là số nguyên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtSL.Text, out int soLuong))
            {
                MessageBox.Show("Số lượng phải là số nguyên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            HangHoa_DTO sp = new HangHoa_DTO
            {
                MASP = txtMaSP.Text.Trim(),
                TENSP = txtTenSP.Text.Trim(),
                GIA = int.Parse(txtGia.Text),
                MOTA = txtMoTa.Text,
                SL = int.Parse(txtSL.Text),
                LOAISP = txtLoaiSP.Text.Trim(),
                SIZE = txtKichCo.Text.Trim()
            };

            bool kq = HangHoa_BUS.LuuSanPham(sp);
            MessageBox.Show(kq ? "Cập nhật thành công." : "Cập nhật thất bại.");
        }

        private void dgvHangHoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Đảm bảo không phải tiêu đề
            {
                DataGridViewRow row = dgvHangHoa.Rows[e.RowIndex];

                txtMaSP.Text = row.Cells["MASP"].Value?.ToString();
                txtTenSP.Text = row.Cells["TENSP"].Value?.ToString();
                txtGia.Text = row.Cells["GIA"].Value?.ToString();
                txtMoTa.Text = row.Cells["MOTA"].Value?.ToString();
                txtSL.Text = row.Cells["SL"].Value?.ToString();
                txtLoaiSP.Text = row.Cells["LOAISP"].Value?.ToString();
                txtKichCo.Text = row.Cells["SIZE"].Value?.ToString();
            }
        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        private void txtMaSP_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
