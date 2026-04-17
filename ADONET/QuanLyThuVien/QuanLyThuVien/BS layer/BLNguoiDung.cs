using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    class BLNguoiDung
    {
        DBMain db = null;

        public BLNguoiDung()
        {
            db = new DBMain(); 
        }

        public int KiemTraDangNhap(string taiKhoan, string matKhau)
        {
            string sql = $"SELECT Quyen FROM NguoiDung WHERE TaiKhoan='{taiKhoan}' AND MatKhau='{matKhau}'";

            DataSet ds = db.ExecuteQueryDataSet(sql, CommandType.Text);

            if (ds.Tables[0].Rows.Count > 0)
            {
                // (1: Admin, 2: Staff, 3: User)
                return Convert.ToInt32(ds.Tables[0].Rows[0]["Quyen"]);
            }
            return -1; 
        }

        public bool ThemNguoiDung(string taiKhoan, string matKhau, string hoTen, ref string err)
        {
            int quyen = 3;
            string sql = $"INSERT INTO NguoiDung (TaiKhoan, MatKhau, HoTen, Quyen) " +
                         $"VALUES ('{taiKhoan}', '{matKhau}', N'{hoTen}', {quyen})";

            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }


        public DataSet LayDanhSachNguoiDung()
        {
            string sql = "SELECT * FROM NguoiDung";
            return db.ExecuteQueryDataSet(sql, CommandType.Text);
        }

        public bool CapNhatNguoiDung(string taiKhoan, string matKhau, string hoTen, int quyen, ref string err)
        {
            string sql = $"UPDATE NguoiDung SET MatKhau='{matKhau}', HoTen=N'{hoTen}', Quyen={quyen} " +
                         $"WHERE TaiKhoan='{taiKhoan}'";
            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }

        public bool XoaNguoiDung(string taiKhoan, ref string err)
        {
            string sql = $"DELETE FROM NguoiDung WHERE TaiKhoan='{taiKhoan}'";
            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }

        public DataSet TimKiemNguoiDung(string keyword)
        {
            string sql = $"SELECT * FROM NguoiDung " +
                         $"WHERE TaiKhoan LIKE '%{keyword}%' " +
                         $"OR HoTen LIKE N'%{keyword}%'";
            return db.ExecuteQueryDataSet(sql, CommandType.Text);
        }
    }
}
