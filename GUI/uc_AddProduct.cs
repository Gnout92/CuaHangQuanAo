using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class uc_AddProduct : UserControl
    {
        public uc_AddProduct()
        {
            InitializeComponent();
        }
        

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearAllControls(this);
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

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            HangHoa_DTO sp = new HangHoa_DTO
            {
                MASP = txtMaSP.Text.Trim(),
                TENSP = txtTenSP.Text.Trim(),
                GIA = int.TryParse(txtGiaSP.Text, out int gia) ? gia : 0,
                MOTA = txtMoTa.Text.Trim(),
                SL = int.TryParse(txtSoLuong.Text, out int sl) ? sl : -1,
                LOAISP = txtLoaiSP.Text.Trim(),
                SIZE = txtKichCo.Text.Trim()
            };

            if (HangHoa_BUS.ThemSanPham(sp, out string message))
            {
                MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm(); // Hàm làm trống các ô nhập
            }
            else
            {
                MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ResetForm()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtGiaSP.Clear();
            txtMoTa.Clear();
            txtSoLuong.Clear();
            txtLoaiSP.Clear();
            txtKichCo.Clear();
            txtMaSP.Focus();
        }

        private void uc_AddProduct_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }
    }
}
        
    
