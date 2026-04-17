using System;
using System.Data;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    class BLThongKe
    {
        DBMain db = null;

        public BLThongKe()
        {
            db = new DBMain();
        }
        public DataSet LayDoanhThuTheoThoiGian(DateTime tuNgay, DateTime denNgay)
        {
            string sql = $"SELECT MaHD, NgayLap, NguoiLap, TongTien " +
                         $"FROM HoaDon " +
                         $"WHERE NgayLap >= '{tuNgay.ToString("yyyy-MM-dd")}' AND NgayLap <= '{denNgay.ToString("yyyy-MM-dd")}'";
            return db.ExecuteQueryDataSet(sql, CommandType.Text);
        }

        public decimal TinhTongDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string sql = $"SELECT SUM(TongTien) as TongDoanhThu " +
                         $"FROM HoaDon " +
                         $"WHERE NgayLap >= '{tuNgay.ToString("yyyy-MM-dd")}' AND NgayLap <= '{denNgay.ToString("yyyy-MM-dd")}'";

            DataSet ds = db.ExecuteQueryDataSet(sql, CommandType.Text);
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0].Rows[0]["TongDoanhThu"] != DBNull.Value)
            {
                return Convert.ToDecimal(ds.Tables[0].Rows[0]["TongDoanhThu"]);
            }
            return 0;
        }

        public int DemSoLuongTaiKhoan(int quyen)
        {
            string sql = $"SELECT COUNT(*) as SoLuong FROM NguoiDung WHERE Quyen = {quyen}";
            DataSet ds = db.ExecuteQueryDataSet(sql, CommandType.Text);

            if (ds.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(ds.Tables[0].Rows[0]["SoLuong"]);
            }
            return 0;
        }
    }
}