using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class uc_AddStaff : UserControl
    {
        public uc_AddStaff()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        private void ClearAllControls(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox)
                    ((TextBox)ctrl).Clear();

                else if (ctrl is ComboBox)
                    ((ComboBox)ctrl).SelectedIndex = -1;

                else if (ctrl is DateTimePicker)
                    ((DateTimePicker)ctrl).Value = DateTime.Now;

                // Nếu control có con, gọi lại chính nó
                if (ctrl.HasChildren)
                    ClearAllControls(ctrl);
            }
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearAllControls(this);
        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }
         

        private void btnThemNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaND.Text) || string.IsNullOrWhiteSpace(txtTenND.Text)
      || cbGioiTinh.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtSDT.Text)
      || string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nd = LayDuLieuTuForm();
            if (cbVaiTro.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn vai trò!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (NguoiDung_BUS.KiemTraTrungMaND(nd.MaND))
            {
                MessageBox.Show("Mã người dùng đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (NguoiDung_BUS.KiemTraTrungUsername(nd.Username))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            if (NguoiDung_BUS.KiemTraTrungMail(nd.Mail))
            {
                MessageBox.Show("Email đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool success = NguoiDung_BUS.ThemNguoiDung(nd);
            if (success)
                MessageBox.Show("Thêm người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Thêm người dùng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private NguoiDung_DTO LayDuLieuTuForm()
        {
            return new NguoiDung_DTO
            {
                MaND = txtMaND.Text.Trim(),
                TenND = txtTenND.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = cbGioiTinh.Text,
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Mail = txtEmail.Text.Trim(),
                QTV = cbVaiTro.SelectedItem?.ToString() == "Quản lý"
            };
        }



        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadNguoiDung()
        {
            dgvNhanVien.DataSource = NguoiDung_BUS.LayTatCa();
            dgvNhanVien.Columns["Pass"].Visible = false;
            dgvNhanVien.Columns["QTV"].Visible = false;
            dgvNhanVien.Columns["TTND"].Visible = false;
        }
        private void uc_AddStaff_Load(object sender, EventArgs e)
        {
            LoadNguoiDung();
            dgvNhanVien.SelectionChanged += dgvNhanVien_SelectionChanged;
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count > 0)
            {
                var row = dgvNhanVien.SelectedRows[0];
                txtMaND.Text = row.Cells["MaND"].Value.ToString();
                txtTenND.Text = row.Cells["TenND"].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                cbGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtEmail.Text = row.Cells["Mail"].Value.ToString();
                cbVaiTro.SelectedItem = (bool)row.Cells["QTV"].Value ? "Quản lý" : "Nhân viên";

            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaND.Text) || string.IsNullOrWhiteSpace(txtTenND.Text)
       || cbGioiTinh.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtSDT.Text)
       || string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy dữ liệu từ form
            var nd = LayDuLieuTuForm();

            // Gọi hàm cập nhật
            bool success = NguoiDung_BUS.CapNhatNguoiDung(nd);
            if (success)
            {
                MessageBox.Show("Cập nhật thông tin người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNguoiDung(); // Tải lại danh sách người dùng
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại. Vui lòng kiểm tra lại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

