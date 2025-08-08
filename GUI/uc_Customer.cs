using BUS;
using ClosedXML.Excel;
using DTO;
using OfficeOpenXml;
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
    public partial class uc_Customer : UserControl
    {
        public uc_Customer()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKH.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa.");
                return;
            }

            try
            {
                DataGridViewRow row = dgvKH.SelectedRows[0];
                KhachHang_DTO kh = new KhachHang_DTO
                {
                    MaKH = row.Cells["MAKH"].Value.ToString(),
                    HoTen = row.Cells["HOTEN"].Value.ToString(),
                    SoDienThoai = row.Cells["SODIENTHOAI"].Value.ToString(),
                    Email = row.Cells["EMAIL"].Value?.ToString(),
                    DiemTichLuy = Convert.ToInt32(row.Cells["DIEMTICHLUY"].Value)
                };

                if (KhachHang_BUS.CapNhatKhachHang(kh))
                {
                    MessageBox.Show("Cập nhật thành công.");
                    dgvKH.DataSource = KhachHang_BUS.LayTatCaKhachHang();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void uc_Customer_Load(object sender, EventArgs e)
        {
            try
            {
                dgvKH.DataSource = KhachHang_BUS.LayTatCaKhachHang();
                cboTim.Items.AddRange(new[] { "Mã KH", "Tên KH", "SĐT" });
                cboTim.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        } 

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKH.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa.");
                return;
            }

            string maKH = dgvKH.SelectedRows[0].Cells["MAKH"].Value.ToString();
            DialogResult rs = MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo);

            if (rs == DialogResult.Yes)
            {
                try
                {
                    if (KhachHang_BUS.XoaKhachHang(maKH))
                    {
                        MessageBox.Show("Xóa thành công.");
                        dgvKH.DataSource = KhachHang_BUS.LayTatCaKhachHang();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void txtTuKhoa_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                string truong = cboTim.SelectedItem.ToString();
                string tuKhoa = txtTuKhoa.Text.Trim();

                if (string.IsNullOrEmpty(tuKhoa))
                {
                    dgvKH.DataSource = KhachHang_BUS.LayTatCaKhachHang();
                }
                else
                {
                    dgvKH.DataSource = KhachHang_BUS.TimKhachHang(truong, tuKhoa);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Xuất danh sách khách hàng",
                    FileName = "DSKhachHang.xlsx"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("KhachHang");

                        // Header
                        for (int i = 0; i < dgvKH.Columns.Count; i++)
                        {
                            ws.Cell(1, i + 1).Value = dgvKH.Columns[i].HeaderText;
                            ws.Cell(1, i + 1).Style.Font.Bold = true;
                            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                        }

                        // Data
                        for (int i = 0; i < dgvKH.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvKH.Columns.Count; j++)
                            {
                                var val = dgvKH.Rows[i].Cells[j].Value;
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

        private void dgvKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
