using BUS;
using DocumentFormat.OpenXml.Spreadsheet;
using DTO;
using LiveCharts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GUI
{
    public partial class uc_DashBroad : UserControl
    {
        public uc_DashBroad()
        {
            InitializeComponent();
            this.Load += uc_DashBroad_Load;

        }
        private void uc_DashBroad_Load(object sender, EventArgs e)
        {
            radioNgay.Checked = true;
            dtpNgayThang.Value = DateTime.Today;
            VeBieuDo();
            HienThiSoLuongTongQuat();
            dgvHoaDon.AutoGenerateColumns = true;
            HoaDon_BUS bus = new HoaDon_BUS(); //  
            List<HoaDon_DTO> dsHoaDon = bus.LayTatCaHoaDon();

            dgvHoaDon.DataSource = dsHoaDon;

        }
        private void HienThiSoLuongTongQuat()
        {
            var info = ThongKe_BUS.LaySoLuongTongQuat();
            lbKH.Text = info.SoLuongKhachHang.ToString();
            lbND.Text = info.SoLuongNguoiDung.ToString();
            lbSP.Text = info.SoLuongSanPham.ToString();
            lbDH.Text = info.SoLuongHoaDon.ToString();
        }

       

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel16_Click(object sender, EventArgs e)
        {

        }

        private void dtpNgayThang_ValueChanged(object sender, EventArgs e)
        {
            VeBieuDo();
        }
        private void VeBieuDo()
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.ChartAreas[0].AxisX.Title = radioNgay.Checked ? "Ngày" : "Tháng";
            chartDoanhThu.ChartAreas[0].AxisY.Title = "Tổng tiền (VND)";
            chartDoanhThu.ChartAreas[0].AxisX.Interval = 1; // ✔️ hiển thị nhãn trục X đầy đủ

            var series = new System.Windows.Forms.DataVisualization.Charting.Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "N0" // ✔️ định dạng tiền tệ
            };

            var data = radioNgay.Checked
                ? ThongKe_BUS.LayDoanhThuTheoNgay(dtpNgayThang.Value.Month, dtpNgayThang.Value.Year)
                : ThongKe_BUS.LayDoanhThuTheoThang(dtpNgayThang.Value.Year);

            if (data.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu doanh thu trong khoảng thời gian này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); // ✔️ thông báo nếu không có dữ liệu
                return;
            }

            foreach (var item in data)
            {
                string label = radioNgay.Checked ? item.MocThoiGian.ToString() : $"Tháng {item.MocThoiGian}";
                series.Points.AddXY(label, item.TongTien);
            }

            chartDoanhThu.Series.Add(series);
        }
       

        private void radioNgay_CheckedChanged(object sender, EventArgs e)
        {
            VeBieuDo();
        }

        private void radioThang_CheckedChanged(object sender, EventArgs e)
        {
            VeBieuDo();
        }

        private void dgvNhanSu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelKH_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void txtTuKhoa_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvNhanSu_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chartDoanhThu_Click(object sender, EventArgs e)
        {

        }
    }
}
