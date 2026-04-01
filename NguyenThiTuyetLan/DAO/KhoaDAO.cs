using NguyenThiTuyetLan;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QuanLySinhVien.DAO
{
    internal class KhoaDAO
    {
        private QLSVDbContext db = null;

        public KhoaDAO()
        {
            db = new QLSVDbContext();
        }

        // getList: Lấy danh sách tất cả các khoa
        public List<Khoa> getList()
        {
            return db.Khoas.ToList();
        }

        // getRow: Lấy thông tin khoa dựa trên mã khoa
        public Khoa getRow(int maKhoa)
        {
            return db.Khoas.FirstOrDefault(m => m.MaKhoa == maKhoa);
        }

        // Insert: Thêm một khoa mới
        public void Insert(Khoa khoa)
        {
            db.Khoas.Add(khoa);
            db.SaveChanges();
        }

        // Update: Cập nhật thông tin khoa
        public void Update(Khoa khoa)
        {
            // Tìm đối tượng khoa hiện tại trong database
            var existingKhoa = db.Khoas.Find(khoa.MaKhoa);

            if (existingKhoa != null)
            {
                // Cập nhật các thuộc tính của khoa hiện tại từ đối tượng khoa mới
                db.Entry(existingKhoa).CurrentValues.SetValues(khoa);
                db.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException("Không tìm thấy khoa với mã khoa được cung cấp.");
            }
        }

        // Delete: Xóa một khoa dựa trên mã khoa
        public void Delete(int maKhoa)
        {
            Khoa khoa = db.Khoas.FirstOrDefault(m => m.MaKhoa == maKhoa);
            if (khoa != null)
            {
                db.Khoas.Remove(khoa);
                db.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException("Không tìm thấy khoa với mã khoa được cung cấp.");
            }
        }
    }
}