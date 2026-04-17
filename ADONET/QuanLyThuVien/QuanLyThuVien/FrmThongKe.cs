using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyThuVien.BS_layer;

namespace QuanLyThuVien
{
    public partial class FrmThongKe : Form
    {
        BLThongKe dbThongKe = new BLThongKe();
        public FrmThongKe()
        {
            InitializeComponent();
        }

        private void btnXemThongKe_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Từ ngày không thể lớn hơn Đến ngày!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataSet ds = dbThongKe.LayDoanhThuTheoThoiGian(tuNgay, denNgay);
            dgvDanhSachHoaDon.DataSource = ds.Tables[0];

            decimal tongDoanhThu = dbThongKe.TinhTongDoanhThu(tuNgay, denNgay);
            lblTongDoanhThu.Text = $"Tổng doanh thu: {tongDoanhThu:N0} VNĐ";
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;

            LoadThongKeTaiKhoan();
        }

        private void LoadThongKeTaiKhoan()
        {
            int soNhanVien = dbThongKe.DemSoLuongTaiKhoan(2);
            int soKhachHang = dbThongKe.DemSoLuongTaiKhoan(3);

            lblSoNhanVien.Text = "Số lượng Nhân viên: " + soNhanVien.ToString();
            lblSoKhachHang.Text = "Số lượng Khách hàng: " + soKhachHang.ToString();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void lblSoNhanVien_Click(object sender, EventArgs e)
        {

        }
    }
}
