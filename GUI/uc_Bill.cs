using CrystalDecisions.CrystalReports.Engine;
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
    public partial class uc_Bill : UserControl
    {
        private string maHD;

        public uc_Bill(string maHD)
        {
            InitializeComponent();
            this.maHD = maHD; // 
        }

    
        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            try
            {
                string reportPath = Path.Combine(Application.StartupPath, "rptBill.rpt");
                ReportDocument rpt = new ReportDocument();
                rpt.Load(reportPath);

                rpt.SetParameterValue("@MaHD", maHD);

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

