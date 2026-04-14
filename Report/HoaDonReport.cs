using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Report
{
    public partial class HoaDonReport : Form
    {
        public HoaDonReport()
        {
            InitializeComponent();
        }

        public void showReport(string reportFilePath, string reportTitle, string recordFilter)
        {
            ReportDocument rpt = new ReportDocument();
            rpt.Load(reportFilePath);

            TableLogOnInfo tableLogonInfo = new TableLogOnInfo();
            tableLogonInfo.ConnectionInfo.ServerName = "WinLong";
            tableLogonInfo.ConnectionInfo.DatabaseName = "QuanLyThuPhiCapNuocSach";
            tableLogonInfo.ConnectionInfo.IntegratedSecurity = true;

            foreach (Table t in rpt.Database.Tables)
            {
                t.ApplyLogOnInfo(tableLogonInfo);
            }

            rpt.RecordSelectionFormula = recordFilter;
            rpt.SummaryInfo.ReportTitle = reportTitle;
            crystalReportViewer_Hoadon.ReportSource = rpt;
        }

        private void HoaDonReport_Load(object sender, System.EventArgs e)
        {

        }

        private void crystalReportViewer_Hoadon_Load(object sender, System.EventArgs e)
        {

        }
    }
}
