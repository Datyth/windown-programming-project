using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    public class BLTheLoai
    {
        public List<TheLoai> LayTheLoai()
        {
            using (QuanLySachNuocNgoaiEntities db = new QuanLySachNuocNgoaiEntities())
            {
                return db.TheLoais.ToList();
            }
        }

        public object LayTheLoaiView()
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from tl in db.TheLoais
                            select new
                            {
                                MaTL = tl.MaTL,
                                TenTL = tl.TenTL
                            };
                return query.ToList();
            }
        }

        public bool ThemTheLoai(string maTL, string tenTL, ref string err)
        {
            try
            {
                using (QuanLySachNuocNgoaiEntities db = new QuanLySachNuocNgoaiEntities())
                {
                    TheLoai tl = new TheLoai();
                    tl.MaTL = maTL;
                    tl.TenTL = tenTL;

                    db.TheLoais.Add(tl);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (System.Exception ex)
            {
                err = ex.Message;
                return false;
            }
        }

        public bool CapNhatTheLoai(string maTL, string tenTL, ref string err)
        {
            try
            {
                using (QuanLySachNuocNgoaiEntities db = new QuanLySachNuocNgoaiEntities())
                {
                    var tl = db.TheLoais.Find(maTL);
                    if (tl != null)
                    {
                        tl.TenTL = tenTL;
                        db.SaveChanges();
                        return true;
                    }
                    err = "Không tìm thấy mã thể loại này!";
                    return false;
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
                return false;
            }
        }

        public bool XoaTheLoai(string maTL, ref string err)
        {
            try
            {
                using (QuanLySachNuocNgoaiEntities db = new QuanLySachNuocNgoaiEntities())
                {
                    var tl = db.TheLoais.Find(maTL);
                    if (tl != null)
                    {
                        db.TheLoais.Remove(tl);
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex) { err = ex.Message; return false; }
        }

        public object TimKiemTheLoaiView(string keyword)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from tl in db.TheLoais
                            where tl.MaTL.Contains(keyword) || tl.TenTL.Contains(keyword)
                            select new
                            {
                                MaTL = tl.MaTL,
                                TenTL = tl.TenTL
                            };
                return query.ToList();
            }
        }
    }
}