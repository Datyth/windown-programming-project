using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    class BLNguoiDung
    {
        public int KiemTraDangNhap(string taiKhoan, string matKhau)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var user = db.NguoiDungs.FirstOrDefault(u => u.TaiKhoan == taiKhoan && u.MatKhau == matKhau);
                return user != null ? (user.Quyen ?? -1) : -1;
            }
        }

        public List<NguoiDung> LayDanhSachNguoiDung()
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                return db.NguoiDungs.ToList();
            }
        }

        public bool ThemNguoiDung(string taiKhoan, string matKhau, string hoTen, ref string err)
        {
            try
            {
                using (var db = new QuanLySachNuocNgoaiEntities())
                {
                    var user = new NguoiDung { TaiKhoan = taiKhoan, MatKhau = matKhau, HoTen = hoTen, Quyen = 3 };
                    db.NguoiDungs.Add(user);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex) { err = ex.Message; return false; }
        }

        public bool CapNhatNguoiDung(string taiKhoan, string matKhau, string hoTen, int quyen, ref string err)
        {
            try
            {
                using (var db = new QuanLySachNuocNgoaiEntities())
                {
                    var user = db.NguoiDungs.Find(taiKhoan);
                    if (user != null)
                    {
                        user.MatKhau = matKhau;
                        user.HoTen = hoTen;
                        user.Quyen = quyen;
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex) { err = ex.Message; return false; }
        }

        public bool XoaNguoiDung(string taiKhoan, ref string err)
        {
            try
            {
                using (var db = new QuanLySachNuocNgoaiEntities())
                {
                    var user = db.NguoiDungs.Find(taiKhoan);
                    if (user != null)
                    {
                        db.NguoiDungs.Remove(user);
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex) { err = ex.Message; return false; }
        }

        public object TimKiemNguoiDungView(string keyword)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from u in db.NguoiDungs
                            where u.TaiKhoan.Contains(keyword) || u.HoTen.Contains(keyword)
                            select new
                            {
                                TaiKhoan = u.TaiKhoan,
                                MatKhau = u.MatKhau,
                                HoTen = u.HoTen,
                                Quyen = u.Quyen
                            };
                return query.ToList();
            }
        }

        public object LayDanhSachNguoiDungView()
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from u in db.NguoiDungs
                            select new
                            {
                                TaiKhoan = u.TaiKhoan,
                                MatKhau = u.MatKhau,
                                HoTen = u.HoTen,
                                Quyen = u.Quyen
                            };
                return query.ToList();
            }
        }
    }
}