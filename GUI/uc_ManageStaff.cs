using BUS;
using ClosedXML.Excel;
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
    public partial class uc_ManageStaff : UserControl
    {

        public uc_ManageStaff()
        {
            InitializeComponent();
        }
        private void LoadDSNguoiDung()
        {
            dgvNguoiDung.DataSource = NguoiDung_BUS.LayTatCa();
        }
        private void cbTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void uc_ManageStaff_Load(object sender, EventArgs e)
        { 
            dgvNguoiDung.AutoGenerateColumns = false;
            LoadDSNguoiDung();           
        }

        private void btnXoaND_Click(object sender, EventArgs e)
        {
            if (dgvNguoiDung.CurrentRow != null)
            {
                string maND = dgvNguoiDung.CurrentRow.Cells["MaND"].Value.ToString();
                var confirm = MessageBox.Show("Bạn có chắc muốn xóa người dùng này?", "Xác nhận", MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes)
                {
                    if (NguoiDung_BUS.XoaNguoiDung(maND))
                        MessageBox.Show("Đã xóa!");
                    else
                        MessageBox.Show("Xóa thất bại!");

                    LoadDSNguoiDung(); // Tải lại danh sách
                }
            }
        } 
        private void btnTimND_Click(object sender, EventArgs e)
        {

            string tuKhoa = txTuKhoa.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa)) return;

            var allUsers = NguoiDung_BUS.LayTatCa();

            List<NguoiDung_DTO> ketQua;

            if (cbTimKiem.SelectedItem.ToString() == "Mã nhân viên")
            {
                ketQua = allUsers.Where(nd => nd.MaND.Contains(tuKhoa)).ToList();
            }
            else if (cbTimKiem.SelectedItem.ToString() == "Họ và tên")
            {
                ketQua = allUsers.Where(nd => nd.TenND.Contains(tuKhoa)).ToList();
            }
            else
            {
                // Mặc định load toàn bộ nếu không chọn đúng
                ketQua = allUsers;            

            }
            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy người dùng nào với từ khóa: " + tuKhoa, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            dgvNguoiDung.DataSource = ketQua;
        }
        

        private void btnThemND_Click(object sender, EventArgs e)
        {
            uc_AddStaff uc =  new uc_AddStaff();

            // Gọi tới Form cha để đổi UserControl
            Form parentForm = this.FindForm();
            if (parentForm is frm_DashBroad mainForm)
            {
                mainForm.LoadUserControl(uc);
            }
        }

        private void dgvNguoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Xuất danh sách nhân viên",
                    FileName = "DSNhanSu.xlsx"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("KhachHang");

                        // Header
                        for (int i = 0; i < dgvNguoiDung.Columns.Count; i++)
                        {
                            ws.Cell(1, i + 1).Value = dgvNguoiDung.Columns[i].HeaderText;
                            ws.Cell(1, i + 1).Style.Font.Bold = true;
                            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                        }

                        // Data
                        for (int i = 0; i < dgvNguoiDung.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvNguoiDung.Columns.Count; j++)
                            {
                                var val = dgvNguoiDung.Rows[i].Cells[j].Value;
                                ws.Cell(i + 2, j + 1).Value = val?.ToString();
                            }
                        }

                        ws.Columns().AdjustToContents(); // Auto fit
                        wb.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }
    }
}
