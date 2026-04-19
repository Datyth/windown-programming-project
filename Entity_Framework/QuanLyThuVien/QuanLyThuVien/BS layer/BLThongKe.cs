using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    class BLThongKe
    {
        public object LayDoanhThuTheoThoiGianView(DateTime tuNgay, DateTime denNgay)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from h in db.HoaDons
                            where h.NgayLap >= tuNgay && h.NgayLap <= denNgay
                            select new
                            {
                                MaHD = h.MaHD,
                                NgayLap = h.NgayLap,
                                NguoiLap = h.NguoiLap,
                                TongTien = h.TongTien
                            };
                return query.ToList();
            }
        }

        public decimal TinhTongDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                return db.HoaDons.Where(h => h.NgayLap >= tuNgay && h.NgayLap <= denNgay)
                                 .Sum(h => (decimal?)h.TongTien) ?? 0;
            }
        }

        public int DemSoLuongTaiKhoan(int quyen)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                return db.NguoiDungs.Count(u => u.Quyen == quyen);
            }
        }
    }
}