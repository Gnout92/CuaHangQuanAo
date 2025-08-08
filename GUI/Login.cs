using BUS;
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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
        }

       

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }
        public void LoadUserControl(UserControl uc)
        {
            panelMain.Controls.Clear();      // Xóa control cũ nếu có
            uc.Dock = DockStyle.Fill;        // Fill toàn bộ panelMain
            panelMain.Controls.Add(uc);      // Thêm UC vào panel
        }
        private void Login_Load(object sender, EventArgs e)
        {
            LoadUserControl(new uc_Login());
        }
    }
}
