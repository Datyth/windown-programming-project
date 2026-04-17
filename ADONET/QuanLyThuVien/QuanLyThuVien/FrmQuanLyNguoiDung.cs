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
    public partial class FrmQuanLyNguoiDung : Form
    {
        DataTable dtNguoiDung = null;
        string err;
        BLNguoiDung dbUser = new BLNguoiDung();

        public FrmQuanLyNguoiDung()
        {
            InitializeComponent();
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
            dtNguoiDung = dbUser.LayDanhSachNguoiDung().Tables[0];
            dgvNguoiDung.DataSource = dtNguoiDung;

            this.panel.Enabled = false;
            this.btnLuu.Enabled = false;
            this.btnSua.Enabled = true;

            txtTimKiem.ResetText();
        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmQuanLyNguoiDung_Load(object sender, EventArgs e)
        {

        }

        private void dgvNguoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = dgvNguoiDung.CurrentCell.RowIndex;
                txtTaiKhoan.Text = dgvNguoiDung.Rows[r].Cells[0].Value.ToString();
                txtMatKhau.Text = dgvNguoiDung.Rows[r].Cells[1].Value.ToString();
                txtHoTen.Text = dgvNguoiDung.Rows[r].Cells[2].Value.ToString();
                cbQuyen.Text = dgvNguoiDung.Rows[r].Cells[3].Value.ToString();
            }
            catch (Exception ex)
            {
                
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string user = txtTaiKhoan.Text.Trim();
            string pass = txtMatKhau.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            int quyen = int.Parse(cbQuyen.Text); 

            bool kq = dbUser.CapNhatNguoiDung(user, pass, hoTen, quyen, ref err);
            if (kq)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else 
            {
                MessageBox.Show("Lỗi: " + err, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            this.panel.Enabled = true;
            this.txtTaiKhoan.Enabled = false;
            this.btnLuu.Enabled = true;
        }

        private void cbQuyen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            try
            {
                if (dtNguoiDung != null) dtNguoiDung.Clear();

                DataSet ds = dbUser.TimKiemNguoiDung(keyword);
                dtNguoiDung = ds.Tables[0];

                dgvNguoiDung.DataSource = dtNguoiDung;
                dgvNguoiDung.AutoResizeColumns();

                if (dtNguoiDung.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy người dùng nào phù hợp!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi");
            }
        }

        private void panel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
