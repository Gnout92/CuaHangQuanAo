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
using System.IO;

namespace GUI
{
    public partial class uc_restore : UserControl
    {
        public uc_restore()
        {
            InitializeComponent();
        }
       
        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            string fileBackup = txtURL.Text.Trim();

            if (string.IsNullOrEmpty(fileBackup) || !File.Exists(fileBackup))
            {
                MessageBox.Show("Vui lòng chọn file backup hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
             
            string tenCSDL = "QuanLiBanHang";  
            string connectionString = @"Data Source=MYLAPTOP\SQLEXPRESS;Initial Catalog=master;Integrated Security=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Bắt đầu phục hồi
                    SqlCommand cmd = new SqlCommand($"ALTER DATABASE {tenCSDL} SET SINGLE_USER WITH ROLLBACK IMMEDIATE", conn);
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand($"RESTORE DATABASE {tenCSDL} FROM DISK = '{fileBackup}' WITH REPLACE", conn);
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand($"ALTER DATABASE {tenCSDL} SET MULTI_USER", conn);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Phục hồi dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi phục hồi dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Backup files (*.bak)|*.bak";
            openFileDialog1.Title = "Chọn file sao lưu (.bak)";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtURL.Text = openFileDialog1.FileName;
            }
        }
    }
}
