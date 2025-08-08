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
    public partial class frm_DashBroad : Form
    {

       
        public frm_DashBroad()
        {
            InitializeComponent();
        }
        public void LoadUserControl(UserControl uc)
        {
            panelMain.Controls.Clear();      // Xóa control cũ nếu có
            uc.Dock = DockStyle.Fill;        // Fill toàn bộ panelMain
            panelMain.Controls.Add(uc);      // Thêm UC vào panel
        }
        private void btnQLNhanSu_Click(object sender, EventArgs e)
        {
            LoadUserControl(new uc_ManageStaff());
        }

        private void btnHangHoa_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();          // Xóa mọi thứ trong panelMain
            panelHangHoa.Visible = true;         // Cho panel hiện
            panelMain.Controls.Add(panelHangHoa); // Thêm panel vào panelMain
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form chính
            Login loginForm = new Login();
            loginForm.Show(); // Hiển thị lại form login
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            LoadUserControl(new uc_AddProduct());
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LoadUserControl(new uc_StaffUpdateProduct());
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void frm_DashBroad_Load(object sender, EventArgs e)
        {
            panelHangHoa.Visible = false;
            panelCaiDat.Visible = false;
            LoadUserControl(new uc_DashBroad());

        }

        private void PanelStatusTrip_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            LoadUserControl(new uc_restore());
        }

        private void btnSaoLuu_Click(object sender, EventArgs e)
        {
           
            LoadUserControl(new uc_Backup());
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();          // Xóa mọi thứ trong panelMain
            panelCaiDat.Visible = true;         // Cho panel hiện
            panelMain.Controls.Add(panelCaiDat); // Thêm panel
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        { 
            LoadUserControl(new uc_DashBroad());
        }

        private void btnKH_Click(object sender, EventArgs e)
        {
            LoadUserControl(new uc_Customer());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        
    }
}
