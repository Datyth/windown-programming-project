using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmMain : Form
    {
        public static bool bIsLogin = false;
        public static int QuyenNguoiDung = -1;
        public static string TaiKhoan = "";
        public FrmMain()
        {
            InitializeComponent();
        }


        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (menuQuanLyDanhSach != null)
                menuQuanLyDanhSach.Enabled = false;

            if (menuThoat != null)
                menuThoat.Enabled = false;

            this.menuQuanLySach.Enabled = false;
            this.menuQuanLyTheLoai.Enabled = false;

            if (menuMuaSach != null)
                this.menuMuaSach.Enabled = false;

            if (menuDangXuat != null)
                this.menuDangXuat.Enabled = false;

            if (menuQuanLyNguoiDung != null)
                this.menuQuanLyNguoiDung.Enabled = false;
        }

        private void menuDangNhap_Click(object sender, EventArgs e)
        {
            FrmDangNhap frmDN = new FrmDangNhap();
            frmDN.ShowDialog();

            if (FrmMain.bIsLogin == true)
            {
                
                this.menuDangXuat.Enabled = true;  
                this.menuDangNhap.Enabled = false;
                this.menuThoat.Enabled = true;    

                this.menuQuanLyDanhSach.Enabled = false;
                this.menuQuanLySach.Enabled = false;
                this.menuQuanLyTheLoai.Enabled = false;
                this.menuQuanLyNguoiDung.Enabled = false;
                this.menuMuaSach.Enabled = false;
                this.menuThongKe.Enabled = true;


                if (QuyenNguoiDung == 1) 
                {
                    this.menuQuanLyDanhSach.Enabled = true;
                    this.menuQuanLySach.Enabled = true;
                    this.menuQuanLyTheLoai.Enabled = true;
                    this.menuQuanLyNguoiDung.Enabled = true;
                    this.menuMuaSach.Enabled = true;
                }
                else if (QuyenNguoiDung == 2) 
                {
                    this.menuQuanLyDanhSach.Enabled = true;
                    this.menuQuanLySach.Enabled = true;
                    this.menuQuanLyTheLoai.Enabled = true;
                    this.menuMuaSach.Enabled = true;
                }
                else if (QuyenNguoiDung == 3) 
                {
                    this.menuMuaSach.Enabled = true;
                }
            }
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi;
            traloi = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Trả lời",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (traloi == DialogResult.OK)
                Application.Exit();
        }

        private void menuQuanLySach_Click(object sender, EventArgs e)
        {
            FrmQuanLySach frmSach = new FrmQuanLySach();
            frmSach.ShowDialog();
        }

        private void menuQuanLyTheLoai_Click(object sender, EventArgs e)
        {
            FrmQuanLyTheLoai frmTheLoai = new FrmQuanLyTheLoai();
            frmTheLoai.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuMuaSach_Click(object sender, EventArgs e)
        {
            FrmUser frmUser = new FrmUser();
            frmUser.ShowDialog();
        }

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult traloi;
            traloi = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (traloi == DialogResult.OK)
            {
                FrmMain.bIsLogin = false;
                FrmMain.QuyenNguoiDung = -1;
                FrmMain.TaiKhoan = "";

                this.menuQuanLyDanhSach.Enabled = false;
                this.menuQuanLySach.Enabled = false;
                this.menuQuanLyTheLoai.Enabled = false;
                this.menuMuaSach.Enabled = false;

                this.menuDangXuat.Enabled = false;

                this.menuDangNhap.Enabled = true;
            }
        }

        private void menuQuanLyNguoiDung_Click(object sender, EventArgs e)
        {
            FrmQuanLyNguoiDung frmQLND = new FrmQuanLyNguoiDung();
            frmQLND.ShowDialog();
        }

        private void menuThongKe_Click(object sender, EventArgs e)
        {
            FrmThongKe frmTK = new FrmThongKe();
            frmTK.ShowDialog();
        }
    }
}
