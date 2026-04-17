using QuanLyThuVien.DB_layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThuVien.BS_layer
{
    class BLHoaDon
    {
        DBMain db = null;

        public BLHoaDon()
        {
            db = new DBMain();
        }

        public bool ThanhToan(string maHD, string nguoiLap, DataTable dtGioHang, ref string err)
        {
            string sql = $"INSERT INTO HoaDon (MaHD, NgayLap, NguoiLap, TongTien) VALUES ('{maHD}', GETDATE(), '{nguoiLap}', 0); \n";
            decimal tongTien = 0;

            foreach (DataRow row in dtGioHang.Rows)
            {
                string maSach = row["MaSach"].ToString();
                int soLuong = Convert.ToInt32(row["SoLuong"]);
                decimal donGiaBan = Convert.ToDecimal(row["DonGia"]);

                tongTien += (soLuong * donGiaBan);

                sql += $"INSERT INTO ChiTietHoaDon (MaHD, MaSach, SoLuong, DonGiaBan) VALUES ('{maHD}', '{maSach}', {soLuong}, {donGiaBan}); \n";
                sql += $"UPDATE Sach SET SoLuongTon = SoLuongTon - {soLuong} WHERE MaSach = '{maSach}'; \n";
            }

            sql += $"UPDATE HoaDon SET TongTien = {tongTien} WHERE MaHD = '{maHD}'; \n";

            return db.MyExecuteNonQuery(sql, CommandType.Text, ref err);
        }

        public DataSet LayChiTietHoaDon(string maHD)
        {
            string sql = $@"SELECT h.MaHD, h.NgayLap, h.NguoiLap, h.TongTien, 
                           s.TenSach, ct.SoLuong, ct.DonGiaBan, (ct.SoLuong * ct.DonGiaBan) as ThanhTien
                    FROM HoaDon h 
                    JOIN ChiTietHoaDon ct ON h.MaHD = ct.MaHD
                    JOIN Sach s ON ct.MaSach = s.MaSach
                    WHERE h.MaHD = '{maHD}'";

            return db.ExecuteQueryDataSet(sql, CommandType.Text);
        }
    }
}
