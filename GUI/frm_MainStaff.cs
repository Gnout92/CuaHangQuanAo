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
    public partial class frm_MainStaff : Form
    {
        public frm_MainStaff()
        {
            InitializeComponent();
        }

        public void LoadUserControl(UserControl uc)
        {
            panelMain.Controls.Clear();      // Xóa control cũ nếu có
            uc.Dock = DockStyle.Fill;        // Fill toàn bộ panelMain
            panelMain.Controls.Add(uc);      // Thêm UC vào panel
        }





        private void btnTaoTk_Click(object sender, EventArgs e)
        {
            LoadUserControl(new uc_StaffAccountCustomer()); // Thêm uc_addcustomer vào panelMain
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            LoadUserControl(new uc_StaffOder());
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form chính
            Login loginForm = new Login();
            loginForm.Show(); // Hiển thị lại form login
        }

        private void btnHangHoa_Click(object sender, EventArgs e)
        {
            LoadUserControl(new uc_StaffUpdateProduct());
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelMain_Paint_1(object sender, PaintEventArgs e)
        {

        }

        

        private void panelStatusTrip_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
