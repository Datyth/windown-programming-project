using Microsoft.Reporting.WinForms;
using QuanLyThuVien.BS_layer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmInHoaDon : Form
    {
        private string _maHD;
        private BLHoaDon dbHD = new BLHoaDon();

        public FrmInHoaDon(string maHD)
        {
            InitializeComponent();
            this._maHD = maHD;
        }

        private void FrmInHoaDon_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                var data = dbHD.LayChiTietHoaDon(_maHD);
                if (data != null && data.Any())
                {
                    string reportPath = Path.Combine(Application.StartupPath, "rptHoaDon.rdlc");

                    if (!File.Exists(reportPath))
                    {
                        MessageBox.Show("Không tìm thấy file thiết kế báo cáo tại: " + reportPath, "Lỗi file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    reportViewer1.LocalReport.ReportPath = reportPath;
                    reportViewer1.LocalReport.DataSources.Clear();

                    ReportDataSource rds = new ReportDataSource("DataSetHoaDon", data);
                    reportViewer1.LocalReport.DataSources.Add(rds);

                    // Bắt các lỗi sinh ra bên trong quá trình render báo cáo
                    reportViewer1.ReportError += (s, ev) =>
                    {
                        MessageBox.Show("Lỗi hiển thị báo cáo: " + ev.Exception.Message, "Lỗi ReportViewer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ev.Handled = true;
                    };

                    // Hiển thị báo cáo
                    reportViewer1.RefreshReport();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu hoặc chi tiết cho mã hóa đơn: " + _maHD, "Thông báo");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi hệ thống khi chuẩn bị dữ liệu in hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}