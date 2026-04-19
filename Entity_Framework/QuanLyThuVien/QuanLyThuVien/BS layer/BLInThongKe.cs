using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    public class ThongKeDoanhThuDTO
    {
        public string MaHD { get; set; }
        public DateTime? NgayLap { get; set; }
        public string NguoiLap { get; set; }
        public decimal? TongTien { get; set; }
    }

    public class BLInThongKe
    {
        public List<ThongKeDoanhThuDTO> LayDuLieuInThongKe(DateTime tuNgay, DateTime denNgay)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from h in db.HoaDons
                            where h.NgayLap >= tuNgay && h.NgayLap <= denNgay
                            select new ThongKeDoanhThuDTO
                            {
                                MaHD = h.MaHD,
                                NgayLap = h.NgayLap,
                                NguoiLap = h.NguoiLap,
                                TongTien = h.TongTien
                            };
                return query.ToList();
            }
        }
    }
}