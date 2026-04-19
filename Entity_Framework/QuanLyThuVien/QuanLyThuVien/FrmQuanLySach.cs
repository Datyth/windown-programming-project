using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuanLyThuVien.BS_layer;
using QuanLyThuVien.DB_layer; 

namespace QuanLyThuVien
{
    public partial class FrmQuanLySach : Form
    {
        bool Them;
        string err;
        BLSach dbSach = new BLSach();
        BLTheLoai dbTheLoai = new BLTheLoai();

        public FrmQuanLySach()
        {
            InitializeComponent();
        }

        private void FrmQuanLySach_Load(object sender, EventArgs e)
        {
            LoadComboBoxTheLoai();
            LoadData();
        }

        void LoadComboBoxTheLoai()
        {
            try
            {
                var listTheLoai = dbTheLoai.LayTheLoai();

                cbTheLoai.DataSource = listTheLoai;
                cbTheLoai.DisplayMember = "TenTL";
                cbTheLoai.ValueMember = "MaTL";    
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh sách thể loại: " + ex.Message);
            }
        }

        void LoadData()
        {
            try
            {
                txtTimKiem.ResetText();

                dgvSach.DataSource = dbSach.LayDanhSachSachView();

                if (dgvSach.Columns["MaTL"] != null)
                {
                    dgvSach.Columns["MaTL"].Visible = false;
                }

                dgvSach.AutoResizeColumns();

                this.txtMaSach.ResetText();
                this.txtTenSach.ResetText();
                this.txtTacGia.ResetText();
                this.txtDonGia.ResetText();
                this.txtSoLuong.ResetText();

                this.panel.Enabled = true;
                this.btnLuu.Enabled = false;
                this.btnHuyBo.Enabled = false;

                this.btnThem.Enabled = true;
                this.btnSua.Enabled = true;
                this.btnTroVe.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lấy được dữ liệu Sách. Lỗi: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Them = true;
            this.panel.Enabled = true;
            this.txtMaSach.Enabled = true;

            this.txtMaSach.ResetText();
            this.txtTenSach.ResetText();
            this.txtTacGia.ResetText();
            this.txtDonGia.ResetText();
            this.txtSoLuong.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuyBo.Enabled = true;
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.txtMaSach.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            this.panel.Enabled = true;
            this.txtMaSach.Enabled = false; 

            this.btnLuu.Enabled = true;
            this.btnHuyBo.Enabled = true;
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.txtTenSach.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();
            string tenSach = txtTenSach.Text.Trim();
            string tacGia = txtTacGia.Text.Trim();

            string maTL = cbTheLoai.SelectedValue?.ToString();

            int namXB = 2026;
            decimal donGia = 0;
            int soLuong = 0;

            decimal.TryParse(txtDonGia.Text.Trim(), out donGia);
            int.TryParse(txtSoLuong.Text.Trim(), out soLuong);

            if (Them)
            {
                if (dbSach.ThemSach(maSach, tenSach, tacGia, maTL, namXB, donGia, soLuong, ref err))
                {
                    LoadData();
                    MessageBox.Show("Thêm sách mới thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi: " + err);
                }
            }
            else
            {
                if (dbSach.CapNhatSach(maSach, tenSach, tacGia, maTL, namXB, donGia, soLuong, ref err))
                {
                    LoadData();
                    MessageBox.Show("Cập nhật thông tin sách thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi: " + err);
                }
            }
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = dgvSach.CurrentCell.RowIndex;
                this.txtMaSach.Text = dgvSach.Rows[r].Cells["MaSach"].Value.ToString();
                this.txtTenSach.Text = dgvSach.Rows[r].Cells["TenSach"].Value.ToString();
                this.txtTacGia.Text = dgvSach.Rows[r].Cells["TacGia"].Value.ToString();

                this.cbTheLoai.SelectedValue = dgvSach.Rows[r].Cells["MaTL"].Value.ToString();

                this.txtDonGia.Text = dgvSach.Rows[r].Cells["DonGia"].Value.ToString();
                this.txtSoLuong.Text = dgvSach.Rows[r].Cells["SoLuongTon"].Value.ToString();
            }
            catch { }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            var ketQua = dbSach.TimKiemSachView(keyword);
            dgvSach.DataSource = ketQua;
            dgvSach.AutoResizeColumns();
        }

        private void btnHuyBo_Click(object sender, EventArgs e) => LoadData();
        private void btnTroVe_Click(object sender, EventArgs e) => this.Close();

        private void dgvSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                int r = dgvSach.CurrentCell.RowIndex;
                DataGridViewRow row = dgvSach.Rows[r];

                this.txtMaSach.Text = row.Cells["MaSach"].Value?.ToString() ?? "";
                this.txtTenSach.Text = row.Cells["TenSach"].Value?.ToString() ?? "";
                this.txtTacGia.Text = row.Cells["TacGia"].Value?.ToString() ?? "";

                if (row.Cells["MaTL"].Value != null)
                {
                    this.cbTheLoai.SelectedValue = row.Cells["MaTL"].Value.ToString();
                }

                this.txtDonGia.Text = row.Cells["DonGia"].Value?.ToString() ?? "0";
                this.txtSoLuong.Text = row.Cells["SoLuongTon"].Value?.ToString() ?? "0";
            }
            catch (Exception ex)
            {
            }
        }

        private void btnReLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}