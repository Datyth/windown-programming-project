using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyThuVien.DB_layer;

namespace QuanLyThuVien.BS_layer
{
    class BLSach
    {
        public bool ThemSach(string maSach, string tenSach, string tacGia, string maTL, int namXB, decimal donGia, int soLuong, ref string err)
        {
            try
            {
                using (var db = new QuanLySachNuocNgoaiEntities())
                {
                    var s = new Sach { MaSach = maSach, TenSach = tenSach, TacGia = tacGia, MaTL = maTL, NamXB = namXB, DonGia = donGia, SoLuongTon = soLuong };
                    db.Saches.Add(s);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex) { err = ex.Message; return false; }
        }

        public bool CapNhatSach(string maSach, string tenSach, string tacGia, string maTL, int namXB, decimal donGia, int soLuong, ref string err)
        {
            try
            {
                using (var db = new QuanLySachNuocNgoaiEntities())
                {   
                    var sach = db.Saches.Find(maSach);

                    if (sach != null)
                    {
                        sach.TenSach = tenSach;
                        sach.TacGia = tacGia;
                        sach.MaTL = maTL;
                        sach.NamXB = namXB;
                        sach.DonGia = donGia;
                        sach.SoLuongTon = soLuong;

                        db.SaveChanges();
                        return true;
                    }
                    else
                    {
                        err = "Không tìm thấy quyển sách có mã: " + maSach;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
                return false;
            }
        }

        public bool XoaSach(string maSach, ref string err)
        {
            try
            {
                using (var db = new QuanLySachNuocNgoaiEntities())
                {
                    var sach = db.Saches.Find(maSach);
                    if (sach != null)
                    {
                        db.Saches.Remove(sach);
                        db.SaveChanges(); 
                        return true;
                    }
                    else
                    {
                        err = "Mã sách không tồn tại!";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
                return false;
            }
        }


        public object LayDanhSachSachView()
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from s in db.Saches
                            select new
                            {
                                MaSach = s.MaSach,
                                TenSach = s.TenSach,
                                TacGia = s.TacGia,
                                MaTL = s.MaTL, 
                                NamXB = s.NamXB,
                                DonGia = s.DonGia,
                                SoLuongTon = s.SoLuongTon
                            };
                return query.ToList();
            }
        }

        public object TimKiemSachView(string keyword)
        {
            using (var db = new QuanLySachNuocNgoaiEntities())
            {
                var query = from s in db.Saches
                            join tl in db.TheLoais on s.MaTL equals tl.MaTL into tlGroup
                            from tl in tlGroup.DefaultIfEmpty()
                            where s.TenSach.Contains(keyword) || s.TacGia.Contains(keyword) || s.MaSach.Contains(keyword)
                            select new
                            {
                                MaSach = s.MaSach,
                                TenSach = s.TenSach,
                                TacGia = s.TacGia,
                                MaTL = s.MaTL,
                                TenTL = tl != null ? tl.TenTL : "",
                                NamXB = s.NamXB,
                                DonGia = s.DonGia,
                                SoLuongTon = s.SoLuongTon
                            };
                return query.ToList();
            }
        }
    }
}