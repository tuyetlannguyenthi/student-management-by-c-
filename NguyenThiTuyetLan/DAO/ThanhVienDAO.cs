using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace NguyenThiTuyetLan.DAO
{
    internal class ThanhVienDAO
    {
        QLSVDbContext db = null;

        public ThanhVienDAO()
        {
            db = new QLSVDbContext();
        }
       

        // getList: Lấy danh sách tất cả các thành viên
        public List<ThanhVien> getList()
        {
            return db.ThanhViens.ToList();
        }

        // getRow: Lấy một thành viên dựa trên tên đăng nhập
        public ThanhVien getRow(string username)
        {
            return db.ThanhViens.Where(m => m.TenDangNhap == username).FirstOrDefault();
        }
        public int getCount()
        {
            return db.ThanhViens.Count();
        }
        // Insert: Thêm một thành viên mới
        public void Insert(ThanhVien thanhvien)
        {
            db.ThanhViens.Add(thanhvien);
            db.SaveChanges();
        }

        // Update: Cập nhật thông tin thành viên
        public void Update(ThanhVien thanhvien)
        {
            db.Entry(thanhvien).State = EntityState.Modified;
            db.SaveChanges();
        }

        // Delete: Xóa một thành viên theo MaTV
        public void Delete(int matv)
        {
            ThanhVien thanhvien = db.ThanhViens.Where(m => m.MaTV == matv).FirstOrDefault();
            if (thanhvien != null)
            {
                db.ThanhViens.Remove(thanhvien);
                db.SaveChanges();
            }
        }

        internal ThanhVien getRow(int selectedMaTV)
        {
            return db.ThanhViens.FirstOrDefault(m => m.MaTV == selectedMaTV);
        }

    }
}