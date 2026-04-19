using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuanLyThuVien.BS_layer;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien
{
    public partial class FrmQuanLyNguoiDung : Form
    {
        string err;
        BLNguoiDung dbUser = new BLNguoiDung();

        public FrmQuanLyNguoiDung()
        {
            InitializeComponent();
        }

        private void FrmQuanLyNguoiDung_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxQuyen();
        }

        void LoadComboBoxQuyen()
        {
            cbQuyen.Items.Clear();
            cbQuyen.Items.Add("1");
            cbQuyen.Items.Add("2"); 
            cbQuyen.Items.Add("3");

            if (cbQuyen.Items.Count > 0)
            {
                cbQuyen.SelectedIndex = 0;
            }
        }

        void LoadData()
        {
            try
            {
                var listUser = dbUser.LayDanhSachNguoiDungView();
                dgvNguoiDung.DataSource = listUser;

                this.panel.Enabled = true;
                this.btnLuu.Enabled = false;
                this.btnSua.Enabled = true;
                this.txtTaiKhoan.Enabled = true;

                txtTimKiem.ResetText();
                dgvNguoiDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi");
            }
        }

        private void dgvNguoiDung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return; 

                int r = dgvNguoiDung.CurrentCell.RowIndex;
                DataGridViewRow row = dgvNguoiDung.Rows[r];

                txtTaiKhoan.Text = row.Cells["TaiKhoan"].Value?.ToString() ?? "";
                txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                cbQuyen.Text = row.Cells["Quyen"].Value?.ToString() ?? "";
            }
            catch { }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string user = txtTaiKhoan.Text.Trim();
            string pass = txtMatKhau.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrEmpty(cbQuyen.Text)) return;
            int quyen = int.Parse(cbQuyen.Text);

            bool kq = dbUser.CapNhatNguoiDung(user, pass, hoTen, quyen, ref err);
            if (kq)
            {
                MessageBox.Show("Cập nhật thông tin người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Lỗi cập nhật: " + err, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            this.panel.Enabled = true;
            this.txtTaiKhoan.Enabled = false; 
            this.btnLuu.Enabled = true;
            this.txtMatKhau.Focus();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            try
            {
                
                var ketQua = dbUser.TimKiemNguoiDungView(keyword);
                dgvNguoiDung.DataSource = ketQua;
                dgvNguoiDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (!((IEnumerable<object>)ketQua).Any())
                {
                    MessageBox.Show("Không tìm thấy người dùng nào phù hợp!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi");
            }
        }

        private void dgvNguoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}