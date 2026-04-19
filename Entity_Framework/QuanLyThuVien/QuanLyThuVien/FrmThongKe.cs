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
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Từ ngày không thể lớn hơn Đến ngày!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var danhSachHD = dbThongKe.LayDoanhThuTheoThoiGianView(tuNgay, denNgay);

                dgvDanhSachHoaDon.DataSource = danhSachHD;

                dgvDanhSachHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                decimal tongDoanhThu = dbThongKe.TinhTongDoanhThu(tuNgay, denNgay);
                lblTongDoanhThu.Text = $"Tổng doanh thu: {tongDoanhThu:N0} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu thống kê: " + ex.Message, "Lỗi");
            }
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;

            LoadThongKeTaiKhoan();
        }

        private void LoadThongKeTaiKhoan()
        {
            try
            {
                int soNhanVien = dbThongKe.DemSoLuongTaiKhoan(2);
                int soKhachHang = dbThongKe.DemSoLuongTaiKhoan(3);

                lblSoNhanVien.Text = "Số lượng Nhân viên: " + soNhanVien.ToString();
                lblSoKhachHang.Text = "Số lượng Khách hàng: " + soKhachHang.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đếm số lượng tài khoản: " + ex.Message);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void lblSoNhanVien_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Từ ngày không thể lớn hơn Đến ngày!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FrmInThongKe frmIn = new FrmInThongKe(tuNgay, denNgay);
            frmIn.ShowDialog();
        }
    }
}