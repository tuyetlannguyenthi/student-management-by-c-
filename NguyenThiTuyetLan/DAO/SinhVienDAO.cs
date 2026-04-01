using NguyenThiTuyetLan;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

internal class SinhVienDAO
{
    private QLSVDbContext db;

    public SinhVienDAO()
    {
        db = new QLSVDbContext();
    }
    public class SinhVienViewModel
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public double DiemTB { get; set; }
        public int MaKhoa { get; set; }
        public string TenKhoa { get; set; } // Thêm tên khoa
    }
    // Lấy danh sách sinh viên
    public List<SinhVien> getList()
    {
        return db.SinhViens.Include(sv => sv.Khoa).ToList();
    }

    // Lấy thông tin sinh viên theo mã sinh viên
    public SinhVien getRow(string masv)
    {
        return db.SinhViens.Where(m => m.MaSV == masv).FirstOrDefault();
    }

    // Thêm sinh viên
    public void Insert(SinhVien sinhvien)
    {
        db.SinhViens.Add(sinhvien);
        db.SaveChanges();
    }

    // Cập nhật thông tin sinh viên
    public void Update(SinhVien sinhvien)
    {
        var existingEntity = db.SinhViens.Find(sinhvien.MaSV);
        if (existingEntity != null)
        {
            // Cập nhật các thuộc tính khác ngoài MaSV
            existingEntity.HoTen = sinhvien.HoTen;
            existingEntity.DiemTB = sinhvien.DiemTB;
            existingEntity.MaKhoa = sinhvien.MaKhoa;

            db.SaveChanges();
        }
        else
        {
            throw new Exception("Sinh viên không tồn tại.");
        }
    }


    // Xóa sinh viên theo mã sinh viên
    public void Delete(string masv)
    {
        SinhVien sinhvien = db.SinhViens.Where(m => m.MaSV == masv).FirstOrDefault();
        if (sinhvien != null)
        {
            db.SinhViens.Remove(sinhvien);
            db.SaveChanges();
        }
    }
}
