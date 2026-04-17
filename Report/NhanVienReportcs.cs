using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Report
{
    public partial class NhanVienReportcs : Form
    {
        public NhanVienReportcs()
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
            crystalReportViewer1.ReportSource = rpt;
        }
        // HÀM NHẬN DỮ LIỆU TỪ MÀN HÌNH CHUYỂN SANG ĐÃ CÓ TRY CATCH
        public void InBaoCaoDanhSach(string reportFilePath, DataTable dataTableDuocTruyenSang)
        {
            try
            {
                ReportDocument rpt = new ReportDocument();
                rpt.Load(reportFilePath);
                // Bắt buộc phải ép tên bảng khớp với DB
                dataTableDuocTruyenSang.TableName = "tblNhanVien";
                // 2. Gắn bảng dữ liệu
                rpt.SetDataSource(dataTableDuocTruyenSang);

                // 3. Hiển thị lên Viewer
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                // Bắt lỗi tại lúc gán Report
                MessageBox.Show("Lỗi trong quá trình tạo cấu trúc báo cáo:\n" + ex.Message,
                                "Lỗi Crystal Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
