using QuanLyThuVien.BS_layer;
using QuanLyThuVien.DB_layer;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace QuanLyThuVien
{
    public partial class FrmQuanLyTheLoai : Form
    {
        bool Them;
        string err;
        BLTheLoai dbTheLoai = new BLTheLoai();

        public FrmQuanLyTheLoai()
        {
            InitializeComponent();
        }

        private void FrmQuanLyTheLoai_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            try
            {
                txtTimKiem.ResetText();
                dgvTheLoai.DataSource = dbTheLoai.LayTheLoaiView();
                dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                this.txtMaTL.ResetText();
                this.txtTenTL.ResetText();

                this.panel.Enabled = true;
                this.btnLuu.Enabled = false;
                this.btnHuyBo.Enabled = false;

                this.btnThem.Enabled = true;
                this.btnSua.Enabled = true;
                this.btnTroVe.Enabled = true;
            }
            catch (Exception)
            {
                MessageBox.Show("Không lấy được nội dung. Lỗi kết nối DB!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Them = true;
            this.txtMaTL.ResetText();
            this.txtTenTL.ResetText();

            this.panel.Enabled = true;
            this.txtMaTL.Enabled = true;

            this.btnLuu.Enabled = true;
            this.btnHuyBo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.txtMaTL.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            this.panel.Enabled = true;
            this.txtMaTL.Enabled = false; 

            this.btnLuu.Enabled = true;
            this.btnHuyBo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.txtTenTL.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maTL = txtMaTL.Text.Trim();
            string tenTL = txtTenTL.Text.Trim();

            if (Them)
            {
                if (dbTheLoai.ThemTheLoai(maTL, tenTL, ref err))
                {
                    LoadData();
                    MessageBox.Show("Đã thêm thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi: " + err);
                }
            }
            else
            {
                if (dbTheLoai.CapNhatTheLoai(maTL, tenTL, ref err))
                {
                    LoadData();
                    MessageBox.Show("Đã cập nhật thành công!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Lỗi: " + err);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                int r = dgvTheLoai.CurrentCell.RowIndex;
                DataGridViewRow row = dgvTheLoai.Rows[r];
                this.txtMaTL.Text = row.Cells["MaTL"].Value?.ToString() ?? "";
                this.txtTenTL.Text = row.Cells["TenTL"].Value?.ToString() ?? "";
            }
            catch { }
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();

            try
            {
                var ketQua = dbTheLoai.TimKiemTheLoaiView(keyword);
                dgvTheLoai.DataSource = ketQua;

                dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (!((IEnumerable<object>)ketQua).Any())
                {
                    MessageBox.Show("Không tìm thấy thể loại nào phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực hiện tìm kiếm: " + ex.Message, "Lỗi");
            }
        }
    }
}