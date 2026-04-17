using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    class BLTheLoai
    {
        DBMain db = null;

        public BLTheLoai()
        {
            db = new DBMain();
        }

        public DataSet LayDanhSachTheLoai()
        {
            string sql = "SELECT * FROM TheLoai";
            return db.ExecuteQueryDataSet(sql, CommandType.Text);
        }

        public bool ThemTheLoai(string maTL, string tenTL, ref string err)
        {
            string sql = $"INSERT INTO TheLoai (MaTL, TenTL) VALUES ('{maTL}', N'{tenTL}')";
            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }

        public bool CapNhatTheLoai(string maTL, string tenTL, ref string err)
        {
            string sql = $"UPDATE TheLoai SET TenTL=N'{tenTL}' WHERE MaTL='{maTL}'";
            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }

        public bool XoaTheLoai(string maTL, ref string err)
        {
            string sql = $"DELETE FROM TheLoai WHERE MaTL='{maTL}'";
            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }

        public DataSet TimKiemTheLoai(string keyword)
        {
            string sql = $"SELECT * FROM TheLoai " +
                         $"WHERE MaTL LIKE '%{keyword}%' " +
                         $"OR TenTL LIKE N'%{keyword}%'";
            return db.ExecuteQueryDataSet(sql, CommandType.Text);
        }

    }
}