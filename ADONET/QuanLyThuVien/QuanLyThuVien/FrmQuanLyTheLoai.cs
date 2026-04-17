using QuanLyThuVien.BS_layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmQuanLyTheLoai : Form
    {
        DataTable dtTheLoai = null;
        bool Them;
        string err;
        BLTheLoai dbTheLoai = new BLTheLoai();
        public FrmQuanLyTheLoai()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            try
            {
                txtTimKiem.ResetText();
                dtTheLoai = new DataTable();
                dtTheLoai.Clear();

                DataSet ds = dbTheLoai.LayDanhSachTheLoai();
                dtTheLoai = ds.Tables[0];

                dgvTheLoai.DataSource = dtTheLoai;
                dgvTheLoai.AutoResizeColumns();

                this.txtMaTL.ResetText();
                this.txtTenTL.ResetText();

                this.panel.Enabled = true;
                this.btnLuu.Enabled = false;
                this.btnHuyBo.Enabled = false;

                this.btnThem.Enabled = true;
                this.btnSua.Enabled = true;
                this.btnTroVe.Enabled = true;
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được nội dung trong table TheLoai. Lỗi kết nối DB!");
            }
        }

        private void FrmQuanLyTheLoai_Load(object sender, EventArgs e)
        {
            LoadData();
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
            this.btnTroVe.Enabled = false;

            this.txtTenTL.Focus();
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
            this.btnTroVe.Enabled = false;

            this.txtMaTL.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maTL = txtMaTL.Text.Trim();
            string tenTL = txtTenTL.Text.Trim();

            if (Them)
            {
                bool kq = dbTheLoai.ThemTheLoai(maTL, tenTL, ref err);

                if (kq)
                {
                    LoadData();
                    MessageBox.Show("Đã thêm thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không thêm được. Lỗi hệ thống: \n" + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                bool kq = dbTheLoai.CapNhatTheLoai(maTL, tenTL, ref err);

                if (kq)
                {
                    LoadData();
                    MessageBox.Show("Đã cập nhật thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không cập nhật được. Lỗi hệ thống: \n" + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.txtMaTL.ResetText();
            this.txtTenTL.ResetText();
            LoadData();
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTheLoai_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = dgvTheLoai.CurrentCell.RowIndex;
                this.txtMaTL.Text = dgvTheLoai.Rows[r].Cells[0].Value.ToString();
                this.txtTenTL.Text = dgvTheLoai.Rows[r].Cells[1].Value.ToString();
            }
            catch (Exception)
            {
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            try
            {
                dtTheLoai.Clear();
                DataSet ds = dbTheLoai.TimKiemTheLoai(keyword);
                dtTheLoai = ds.Tables[0];

                dgvTheLoai.DataSource = dtTheLoai;
                dgvTheLoai.AutoResizeColumns();
            }
            catch (SqlException)
            {
                MessageBox.Show("Lỗi kết nối hoặc truy vấn dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
