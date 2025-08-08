using BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class uc_ForgetPass : UserControl
    {
        private string otpCode;
        private string currentMaND;
        private DateTime otpTime;

        public uc_ForgetPass()
        {
            InitializeComponent();
            txtMKMoi.UseSystemPasswordChar = true;

            // Ngăn người dùng thao tác khi chưa sẵn sàng
            txtMaXacNhan.Enabled = false;
            btnXacNhanMa.Enabled = false;
            txtMKMoi.Enabled = false;
            btnDoiMK.Enabled = false;
        }
        private string TaoOTP()
        {
            Random rnd = new Random();
            return rnd.Next(100000, 999999).ToString();
        }
        private void btnGuiMa_Click(object sender, EventArgs e)
        {
            string maND = txtMaND.Text.Trim();
            string email = txtMail.Text.Trim();

            // Kiểm tra mã người dùng và email 
            if (NguoiDung_BUS.KiemTraMailHopLe(maND, email))
            {
                otpCode = TaoOTP(); // Tạo mã OTP
                currentMaND = maND;
                otpTime = DateTime.Now;

                GuiEmailOTP(email, otpCode);
                MessageBox.Show("Mã xác nhận đã gửi đến email.");

                txtMaXacNhan.Enabled = true;
                btnXacNhanMa.Enabled = true;
            }
            else
            {
                MessageBox.Show("Mã người dùng hoặc email không hợp lệ.");
            }
        }


        private void btnXacNhanMa_Click(object sender, EventArgs e)
        {
            btnDoiMK.Enabled = false;
            txtMKMoi.Enabled = false;

            if ((DateTime.Now - otpTime).TotalMinutes > 5)
            {
                MessageBox.Show("Mã OTP đã hết hạn. Vui lòng gửi lại mã mới.");
                return;
            }

            if (txtMaXacNhan.Text.Trim() == otpCode)
            {
                MessageBox.Show("Xác thực thành công. Mời nhập mật khẩu mới.");
                txtMKMoi.Enabled = true;
                btnDoiMK.Enabled = true;
            }
            else
            {
                MessageBox.Show("Mã xác thực không đúng.");
            }
        }

        private void GuiEmailOTP(string toEmail, string otp)
        {
            var from = new MailAddress("your-email@gmail.com", "Quản lý người dùng");
            var to = new MailAddress(toEmail);
            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(""/*nhập email của bạn*/, "" /*nhập mật khẩu*/)
            };
            using (var msg = new MailMessage(from, to)
            {
                Subject = "Mã xác thực đổi mật khẩu",
                Body = $"<h3>Mã OTP của bạn là: <b>{otp}</b></h3>",
                IsBodyHtml = true
            })
            {
                smtp.Send(msg);
            }
        }

        private void txtMaXacNhan_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            string newPass = txtMKMoi.Text.Trim();
            if (string.IsNullOrWhiteSpace(newPass))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới.");
                return;
            }

            string hashedPassword = NguoiDung_BUS.HashPassword(newPass);//MaHoaMD5(password);

            if (NguoiDung_BUS.DoiMatKhau(currentMaND, hashedPassword))
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Hide();
                Login login = new Login();
                login.Show();
            }
            else
            {
                MessageBox.Show("Lỗi khi cập nhật mật khẩu.");
            }
        }


        private void uc_ForgetPass_Load(object sender, EventArgs e)
        {
            
        }

        private void cboxHienMK_CheckedChanged(object sender, EventArgs e)
        {
            txtMKMoi.UseSystemPasswordChar = !cboxHienMK.Checked; // Đảo ngược chế độ ẩn
        }

        private void ptbThoat_Click(object sender, EventArgs e)
        {
            uc_Login uc = new uc_Login();

            // Gọi tới Form cha để đổi UserControl
            Form parentForm = this.FindForm();
            if (parentForm is Login mainForm)
            {
                mainForm.LoadUserControl(uc);
            }
        }
    }
}
