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
    public partial class FrmDangNhap : Form
    {
        BLNguoiDung dbUser = new BLNguoiDung();
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {

        }

        public static int QuyenNguoiDung = -1;

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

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
                MessageBox.Show("Không đúng tên người dùng hoặc mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUser.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi;
            traloi = MessageBox.Show("Bạn có muốn hủy đăng nhập?", "Trả lời",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (traloi == DialogResult.OK)
                this.Close();
        }

        private void btnMoDangKy_Click(object sender, EventArgs e)
        {
            FrmDangKy frmDK = new FrmDangKy();
            frmDK.ShowDialog();
        }
    }
}
