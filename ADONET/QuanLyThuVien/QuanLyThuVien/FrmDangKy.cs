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
    public partial class FrmDangKy : Form
    {
        BLNguoiDung dbUser = new BLNguoiDung();
        public FrmDangKy()
        {
            InitializeComponent();
            txtMatKhau.PasswordChar = '*';
            txtXacNhanMatKhau.PasswordChar = '*';
        }

        private void FrmDangKy_Load(object sender, EventArgs e)
        {

        }

        private void btnXacNhanDangKy_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string xacNhan = txtXacNhanMatKhau.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string err = "";

            if (string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhau != xacNhan)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool kq = dbUser.ThemNguoiDung(taiKhoan, matKhau, hoTen, ref err);

            if (kq)
            {
                MessageBox.Show("Đăng ký tài khoản thành công! Bạn có thể đăng nhập ngay bây giờ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); 
            }
            else
            {
                if (err.Contains("PRIMARY KEY") || err.Contains("duplicate"))
                {
                    MessageBox.Show("Tên tài khoản này đã tồn tại. Vui lòng chọn tên khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Không thể đăng ký. Lỗi hệ thống: \n" + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
