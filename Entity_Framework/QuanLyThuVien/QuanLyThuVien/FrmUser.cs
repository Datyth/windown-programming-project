using QuanLyThuVien.BS_layer;
using QuanLyThuVien.DB_layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmUser : Form
    {
        BLSach dbSach = new BLSach();
        BLHoaDon dbHoaDon = new BLHoaDon();

        DataTable dtGioHang = null;

        public FrmUser()
        {
            InitializeComponent();
            KhoiTaoGioHang();
            LoadDanhSachSach();
        }

        private void FrmUser_Load(object sender, EventArgs e)
        {

        }

        void KhoiTaoGioHang()
        {
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaSach", typeof(string));
            dtGioHang.Columns.Add("TenSach", typeof(string));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("SoLuong", typeof(int));

            dgvGioHang.DataSource = dtGioHang;

            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        void LoadDanhSachSach()
        {
            try
            {
                dgvSach.DataSource = dbSach.LayDanhSachSachView();
                if (dgvSach.Columns["MaTL"] != null)
                {
                    dgvSach.Columns["MaTL"].Visible = false;
                }

                dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sách: " + ex.Message);
            }
        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (dgvSach.CurrentCell == null || dgvSach.CurrentCell.RowIndex < 0) return;

            try
            {
                int r = dgvSach.CurrentCell.RowIndex;
                DataGridViewRow row = dgvSach.Rows[r];

                string maSach = row.Cells["MaSach"].Value?.ToString();
                string tenSach = row.Cells["TenSach"].Value?.ToString();

                decimal donGia = 0;
                decimal.TryParse(row.Cells["DonGia"].Value?.ToString(), out donGia);

                int soLuongTon = 0;
                int.TryParse(row.Cells["SoLuongTon"].Value?.ToString(), out soLuongTon);

                if (string.IsNullOrEmpty(maSach)) return;

                int soLuongMua = 0;
                if (!int.TryParse(txtSoLuongMua.Text, out soLuongMua) || soLuongMua <= 0)
                {
                    MessageBox.Show("Vui lòng nhập số lượng mua hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (soLuongMua > soLuongTon)
                {
                    MessageBox.Show($"Sách này chỉ còn {soLuongTon} cuốn trong kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool daCoTrongGio = false;
                foreach (DataRow dr in dtGioHang.Rows)
                {
                    if (dr["MaSach"].ToString() == maSach)
                    {
                        int soLuongDaCo = Convert.ToInt32(dr["SoLuong"]);
                        if (soLuongDaCo + soLuongMua > soLuongTon)
                        {
                            MessageBox.Show($"Bạn đã có {soLuongDaCo} cuốn trong giỏ. Không thể thêm tiếp vì vượt quá số lượng tồn kho ({soLuongTon})!", "Cảnh báo");
                            return;
                        }

                        dr["SoLuong"] = soLuongDaCo + soLuongMua;
                        daCoTrongGio = true;
                        break;
                    }
                }

                if (!daCoTrongGio)
                {
                    dtGioHang.Rows.Add(maSach, tenSach, donGia, soLuongMua);
                }

                MessageBox.Show($"Đã thêm '{tenSach}' vào giỏ hàng!");
                txtSoLuongMua.ResetText();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm vào giỏ: " + ex.Message);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHD = "HD" + DateTime.Now.ToString("ddHHmmss");

            string err = "";
            string nguoiLap = FrmMain.TaiKhoan;

            if (string.IsNullOrEmpty(nguoiLap))
            {
                nguoiLap = null;
            }

            bool kq = dbHoaDon.ThanhToan(maHD, nguoiLap, dtGioHang, ref err);

            if (kq)
            {
                MessageBox.Show("Thanh toán thành công! Hệ thống đang khởi tạo hóa đơn...", "Thành công");

                FrmInHoaDon frmIn = new FrmInHoaDon(maHD);
                frmIn.ShowDialog();

                dtGioHang.Clear();
                LoadDanhSachSach();
            }
            else
            {
                MessageBox.Show("Lỗi thanh toán: \n" + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            try
            {
                var ketQua = dbSach.TimKiemSachView(keyword);
                dgvSach.DataSource = ketQua;

                if (dgvSach.Columns["MaTL"] != null)
                {
                    dgvSach.Columns["MaTL"].Visible = false;
                }
                dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (!((IEnumerable<object>)ketQua).Any())
                {
                    MessageBox.Show("Không tìm thấy sách nào khớp với từ khóa!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi tìm kiếm: " + ex.Message, "Lỗi");
            }
        }
    }
}