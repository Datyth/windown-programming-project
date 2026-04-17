using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyThuVien.BS_layer;

namespace QuanLyThuVien
{
    public partial class FrmQuanLySach : Form
    {
        DataTable dtSach = null;
        bool Them;
        string err;
        BLSach dbSach = new BLSach();
        BLTheLoai dbTheLoai = new BLTheLoai();
        public FrmQuanLySach()
        {
            InitializeComponent();
            LoadComboBoxTheLoai();
            LoadData();
        }

        void LoadData()
        {
            try
            {
                txtTimKiem.ResetText();
                dtSach = new DataTable();
                dtSach.Clear();

                DataSet ds = dbSach.LayDanhSachSach();
                dtSach = ds.Tables[0];

                dgvSach.DataSource = dtSach;
                dgvSach.AutoResizeColumns();

                this.txtMaSach.ResetText();
                this.txtTenSach.ResetText();
                this.txtTacGia.ResetText();
                this.cbTheLoai.ResetText();
                this.txtDonGia.ResetText();
                this.txtSoLuong.ResetText();

                this.panel.Enabled = false;
                this.btnLuu.Enabled = false;
                this.btnHuyBo.Enabled = false;

                this.btnThem.Enabled = true;
                this.btnSua.Enabled = true;
                this.btnTroVe.Enabled = true;
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được nội dung trong table Sach. Lỗi kết nối DB!");
            }
        }

        void LoadComboBoxTheLoai()
        {
            try
            {
                DataSet dsTheLoai = dbTheLoai.LayDanhSachTheLoai();
                DataTable dtTheLoai = dsTheLoai.Tables[0];

                cbTheLoai.DataSource = dtTheLoai;
                cbTheLoai.DisplayMember = "TenTL";
                cbTheLoai.ValueMember = "MaTL";
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được danh sách Thể loại!");
            }
        }

        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            LoadComboBoxTheLoai();
        }

        private void btnReLoad_Click(object sender, EventArgs e)
        {;
            LoadComboBoxTheLoai();
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Them = true;

            this.panel.Enabled = true;
            this.txtMaSach.Enabled = true;

            this.txtMaSach.ResetText();
            this.txtTenSach.ResetText();
            this.txtTacGia.ResetText();
            this.cbTheLoai.ResetText();
            this.txtDonGia.ResetText();
            this.txtSoLuong.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuyBo.Enabled = true;
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnTroVe.Enabled = false;

            this.txtMaSach.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;

            this.panel.Enabled = true;

            // primary key -> can not edit
            this.txtMaSach.Enabled = false;

            this.btnLuu.Enabled = true;
            this.btnHuyBo.Enabled = true;
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnTroVe.Enabled = false;

            this.txtTenSach.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();
            string tenSach = txtTenSach.Text.Trim();
            string tacGia = txtTacGia.Text.Trim();
            string maTL = cbTheLoai.SelectedValue.ToString();

            int namXB = 2026;
            decimal donGia = 0;
            int soLuong = 0;

            decimal.TryParse(txtDonGia.Text.Trim(), out donGia);
            int.TryParse(txtSoLuong.Text.Trim(), out soLuong);

            if (Them)
            {
                // Kiểm tra kết quả trả về của hàm ThemSach
                bool kq = dbSach.ThemSach(maSach, tenSach, tacGia, maTL, namXB, donGia, soLuong, ref err);

                if (kq) // Nếu kq == true (Thêm thành công vào DB)
                {
                    LoadData();
                    MessageBox.Show("Đã thêm sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // Nếu kq == false (Có lỗi từ DB)
                {
                    MessageBox.Show("Không thêm được. Lỗi hệ thống: \n" + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Làm tương tự cho phần Cập nhật
                bool kq = dbSach.CapNhatSach(maSach, tenSach, tacGia, maTL, namXB, donGia, soLuong, ref err);

                if (kq)
                {
                    LoadData();
                    MessageBox.Show("Đã cập nhật sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không cập nhật được. Lỗi hệ thống: \n" + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = dgvSach.CurrentCell.RowIndex;
                this.txtMaSach.Text = dgvSach.Rows[r].Cells[0].Value.ToString();
                this.txtTenSach.Text = dgvSach.Rows[r].Cells[1].Value.ToString();
                this.txtTacGia.Text = dgvSach.Rows[r].Cells[2].Value.ToString();
                this.cbTheLoai.Text = dgvSach.Rows[r].Cells[3].Value.ToString();
                this.txtDonGia.Text = dgvSach.Rows[r].Cells[5].Value.ToString();
                this.txtSoLuong.Text = dgvSach.Rows[r].Cells[6].Value.ToString();
            }
            catch (Exception ex)
            {
            }
        }

        private void cbTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {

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
                dgvSach.AutoResizeColumns();
            }
            catch (SqlException)
            {
                MessageBox.Show("Lỗi kết nối hoặc truy vấn dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
