using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class uc_Backup : UserControl
    {
        public uc_Backup()
        {
            InitializeComponent();
        }
        string connectionString = "Data Source= MYLAPTOP\\SQLEXPRESS;Initial Catalog=master;Integrated Security=True"; // Dùng 'master' để restore
        string tenCSDL = "QuanLiBanHang";
        private void btnSaoLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtURL.Text))
            {
                MessageBox.Show("Vui lòng chọn đường dẫn lưu file .bak!", "Thông báo");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string backupQuery = $"BACKUP DATABASE {tenCSDL} TO DISK = N'{txtURL.Text}'";
                    SqlCommand cmd = new SqlCommand(backupQuery, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Sao lưu thành công!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sao lưu: " + ex.Message);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Backup Files|*.bak";
            saveFileDialog.Title = "Chọn nơi lưu file sao lưu";
            saveFileDialog.FileName = $"{tenCSDL}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtURL.Text = saveFileDialog.FileName;
            }
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void uc_Backup_Load(object sender, EventArgs e)
        {

        }
    }
}
