using Microsoft.Reporting.WinForms;
using QuanLyThuVien.BS_layer;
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

            this.reportViewer1.RefreshReport();
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                DataTable dt = dbHD.LayChiTietHoaDon(_maHD).Tables[0];

                if (dt.Rows.Count > 0)
                {
                    string reportPath = Path.Combine(Application.StartupPath, "rptHoaDon.rdlc");

                    if (!File.Exists(reportPath))
                    {
                        MessageBox.Show("Không tìm thấy file thiết kế báo cáo tại: " + reportPath, "Lỗi file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    reportViewer1.LocalReport.ReportPath = reportPath;
                    reportViewer1.LocalReport.DataSources.Clear();

                    ReportDataSource rds = new ReportDataSource("DataSetHoaDon", dt);
                    reportViewer1.LocalReport.DataSources.Add(rds);

                    reportViewer1.ReportError += (s, ev) =>
                    {
                        MessageBox.Show("Lỗi hiển thị báo cáo: " + ev.Exception.Message, "Lỗi ReportViewer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ev.Handled = true;
                    };

                    reportViewer1.RefreshReport();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu cho mã hóa đơn: " + _maHD, "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
