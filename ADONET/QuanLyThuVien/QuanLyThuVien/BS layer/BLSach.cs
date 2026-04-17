using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    class BLSach
    {
        DBMain db = null;

        public BLSach()
        {
            db = new DBMain();
        }

        public DataSet LayDanhSachSach()
        {
            string sql = "SELECT * FROM Sach";
            return db.ExecuteQueryDataSet(sql, CommandType.Text);
        }

        public bool ThemSach(string maSach, string tenSach, string tacGia, string maTL, int namXB, decimal donGia, int soLuong, ref string err)
        {
            string sql = $"INSERT INTO Sach (MaSach, TenSach, TacGia, MaTL, NamXB, DonGia, SoLuongTon) " +
                         $"VALUES ('{maSach}', N'{tenSach}', N'{tacGia}', '{maTL}', {namXB}, {donGia}, {soLuong})";

            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }

        public bool CapNhatSach(string maSach, string tenSach, string tacGia, string maTL, int namXB, decimal donGia, int soLuong, ref string err)
        {
            string sql = $"UPDATE Sach " +
                         $"SET TenSach=N'{tenSach}', TacGia=N'{tacGia}', MaTL='{maTL}', NamXB={namXB}, DonGia={donGia}, SoLuongTon={soLuong} " +
                         $"WHERE MaSach='{maSach}'";

            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }

        public DataSet TimKiemSach(string keyword)
        {
            string sql = $"SELECT * FROM Sach " +
                         $"WHERE MaSach LIKE '%{keyword}%' " +
                         $"OR TenSach LIKE N'%{keyword}%' " +
                         $"OR TacGia LIKE N'%{keyword}%'";
            return db.ExecuteQueryDataSet(sql, CommandType.Text);
        }

    }
}
