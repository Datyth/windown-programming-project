using System;
using System.Windows.Forms;
using QuanLyThuVien.BS_layer;

namespace QuanLyThuVien
{
    public partial class FrmDangNhap : Form
    {
        BLNguoiDung dbUser = new BLNguoiDung();

        public FrmDangNhap()
        {
            InitializeComponent();

            txtPass.PasswordChar = '*';
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {
            txtUser.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrEmpty(user)) txtUser.Focus();
                else txtPass.Focus();
                return;
            }

            int quyen = dbUser.KiemTraDangNhap(user, pass);

            if (quyen != -1)
            {
                FrmMain.bIsLogin = true;
                FrmMain.QuyenNguoiDung = quyen;
                FrmMain.TaiKhoan = user;

                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);

                txtPass.Clear();
                txtUser.Focus();
                txtUser.SelectAll();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc chắn muốn hủy đăng nhập và thoát?", "Xác nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (traloi == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void btnMoDangKy_Click(object sender, EventArgs e)
        {
            FrmDangKy frmDK = new FrmDangKy();
            frmDK.ShowDialog();
        }
    }
}