using Microsoft.Reporting.WinForms;
using QuanLyThuVien.BS_layer;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmInThongKe : Form
    {
        private DateTime _tuNgay;
        private DateTime _denNgay;
        private BLInThongKe dbInThongKe = new BLInThongKe();

        public FrmInThongKe(DateTime tuNgay, DateTime denNgay)
        {
            InitializeComponent();
            _tuNgay = tuNgay;
            _denNgay = denNgay;
        }

        private void FrmInThongKe_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                var data = dbInThongKe.LayDuLieuInThongKe(_tuNgay, _denNgay);

                if (data != null && data.Any())
                {
                    string reportPath = Path.Combine(Application.StartupPath, "rptThongKe.rdlc");

                    if (!File.Exists(reportPath))
                    {
                        MessageBox.Show("Không tìm thấy file: " + reportPath, "Lỗi file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    reportViewer1.LocalReport.ReportPath = reportPath;
                    reportViewer1.LocalReport.DataSources.Clear();

                  
                    ReportDataSource rds = new ReportDataSource("DataSetThongKe", data);
                    reportViewer1.LocalReport.DataSources.Add(rds);

                    reportViewer1.RefreshReport();
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu doanh thu trong khoảng thời gian này để in!", "Thông báo");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi in thống kê: " + ex.Message, "Lỗi");
            }
        }
    }
}