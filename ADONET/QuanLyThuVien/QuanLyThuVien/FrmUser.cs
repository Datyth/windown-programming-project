using QuanLyThuVien.BS_layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmUser : Form
    {
        BLSach dbSach = new BLSach();
        BLHoaDon dbHoaDon = new BLHoaDon();
        DataTable dtSach = null;
        DataTable dtGioHang = null;

        public FrmUser()
        {
            InitializeComponent();
            KhoiTaoGioHang();
            LoadDanhSachSach();
        }
        void KhoiTaoGioHang()
        {
            // Tạo cấu trúc bảng ảo cho giỏ hàng
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaSach", typeof(string));
            dtGioHang.Columns.Add("TenSach", typeof(string));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("SoLuong", typeof(int));

            dgvGioHang.DataSource = dtGioHang;
        }

        void LoadDanhSachSach()
        {
            // Lấy danh sách sách từ BLSach tương tự như FrmQuanLySach
            DataSet ds = dbSach.LayDanhSachSach();
            dtSach = ds.Tables[0];
            dgvSach.DataSource = dtSach;
        }

        private void FrmUser_Load(object sender, EventArgs e)
        {

        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (dgvSach.CurrentCell == null) return;

            int r = dgvSach.CurrentCell.RowIndex;
            string maSach = dgvSach.Rows[r].Cells["MaSach"].Value.ToString();
            string tenSach = dgvSach.Rows[r].Cells["TenSach"].Value.ToString();
            decimal donGia = Convert.ToDecimal(dgvSach.Rows[r].Cells["DonGia"].Value);

            int soLuongMua = 0;
            if (!int.TryParse(txtSoLuongMua.Text, out soLuongMua) || soLuongMua <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ!");
                return;
            }

            // Thêm vào giỏ hàng (dtGioHang)
            dtGioHang.Rows.Add(maSach, tenSach, donGia, soLuongMua);
            MessageBox.Show("Đã thêm vào giỏ hàng!");
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");
                return;
            }

            string maHD = "HD" + DateTime.Now.ToString("mmss");
            string err = "";

            string nguoiLap = FrmMain.TaiKhoan;

            if (string.IsNullOrEmpty(nguoiLap))
            {
                nguoiLap = "admin";
            }

            bool kq = dbHoaDon.ThanhToan(maHD, nguoiLap, dtGioHang, ref err);

            if (kq)
            {
                MessageBox.Show("Thanh toán thành công!");

                FrmInHoaDon frmIn = new FrmInHoaDon(maHD);
                frmIn.ShowDialog();

                dtGioHang.Clear();
                LoadDanhSachSach();
            }
            else
            {
                MessageBox.Show("Lỗi thanh toán: \n" + err);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            try
            {
                dtSach.Clear();
                DataSet ds = dbSach.TimKiemSach(keyword);
                dtSach = ds.Tables[0];

                dgvSach.DataSource = dtSach;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
