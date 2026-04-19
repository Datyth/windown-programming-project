using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    class BLHoaDon
    {
        public class HoaDonDTO
        {
            public string MaHD { get; set; }
            public DateTime? NgayLap { get; set; }
            public string NguoiLap { get; set; }
            public decimal? TongTien { get; set; }
            public string TenSach { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGiaBan { get; set; }
            public decimal ThanhTien { get; set; }
        }

        public bool ThanhToan(string maHD, string nguoiLap, DataTable dtGioHang, ref string err)
        {
            try
            {
                using (var db = new QuanLySachNuocNgoaiEntities())
                {
                    var hd = new HoaDon { MaHD = maHD, NgayLap = DateTime.Now, NguoiLap = nguoiLap, TongTien = 0 };
                    db.HoaDons.Add(hd);

                    decimal tongTien = 0;

                    foreach (DataRow row in dtGioHang.Rows)
                    {
                        string maSach = row["MaSach"].ToString();
                        int soLuong = Convert.ToInt32(row["SoLuong"]);
                        decimal donGia = Convert.ToDecimal(row["DonGia"]);

                        tongTien += (soLuong * donGia);

                        var ct = new ChiTietHoaDon { MaHD = maHD, MaSach = maSach, SoLuong = soLuong, DonGiaBan = donGia };
                        db.ChiTietHoaDons.Add(ct);

                        var sach = db.Saches.Find(maSach);
                        if (sach != null)
                        {
                            sach.SoLuongTon -= soLuong;
                        }
                    }

                    hd.TongTien = tongTien;

                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
                return false;
            }
        }

        public List<HoaDonDTO> LayChiTietHoaDon(string maHD)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from hd in db.HoaDons
                            join ct in db.ChiTietHoaDons on hd.MaHD equals ct.MaHD
                            join s in db.Saches on ct.MaSach equals s.MaSach
                            where hd.MaHD == maHD
                            select new HoaDonDTO 
                            {
                                MaHD = hd.MaHD,
                                NgayLap = hd.NgayLap,
                                NguoiLap = hd.NguoiLap,
                                TongTien = hd.TongTien,
                                TenSach = s.TenSach,
                                SoLuong = ct.SoLuong,
                                DonGiaBan = ct.DonGiaBan,
                                ThanhTien = ct.SoLuong * ct.DonGiaBan
                            };
                return query.ToList();
            }
        }
    }
}