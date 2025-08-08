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
using DTO;
namespace GUI
{
    public partial class uc_Login : UserControl
    {
        public uc_Login()
        {
            InitializeComponent();
            txtPass.UseSystemPasswordChar = true;
        }
      
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            //  mã hóa mật khẩu MD5 giống như trong DB:
            string hashedPassword = NguoiDung_BUS.HashPassword(password);//MaHoaMD5(password);

            DataTable dt = NguoiDung_BUS.DangNhap(username, hashedPassword);

            if (dt.Rows.Count > 0)
            {
                bool isAdmin = Convert.ToBoolean(dt.Rows[0]["QTV"]);

                // Gán session cho cả admin và nhân viên
                Session_DTO.Username = username;

                this.Hide();

                if (isAdmin)
                {
                    frm_DashBroad f = new frm_DashBroad();
                    f.Show();
                }
                else
                {
                    Session_DTO.Username = username;

                    frm_MainStaff f = new frm_MainStaff();
                    f.Show();
                }

            
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void lbQuenMK_Click(object sender, EventArgs e)
        {
            uc_ForgetPass uc = new uc_ForgetPass();

            // Gọi tới Form cha để đổi UserControl
            Form parentForm = this.FindForm();
            if (parentForm is Login mainForm)
            {
                mainForm.LoadUserControl(uc);
            }
        }

        

        private void cboxHienMK_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !cboxHienMK.Checked;
        }

    }
}
