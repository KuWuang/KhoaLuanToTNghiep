using WebsiteSinhDeTuDong.Data;
using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly AppDbContext _db;
        public SubjectService(AppDbContext db) { _db = db; }

        public List<MonHoc> GetAllSubjects()
        {
            return _db.MonHoc.OrderByDescending(s => s.CreatedAt).ToList();
        }

        public MonHoc GetSubjectById(int id)
        {
            return _db.MonHoc.FirstOrDefault(s => s.Id == id);
        }

        public void AddSubject(MonHoc subject)
        {
            subject.CreatedAt = DateTime.Now;
            _db.MonHoc.Add(subject);
            _db.SaveChanges();
        }

        public void UpdateSubject(MonHoc subject)
        {
            var existing = _db.MonHoc.FirstOrDefault(s => s.Id == subject.Id);
            if (existing != null)
            {
                existing.TenMonHoc = subject.TenMonHoc;
                existing.MaMonHoc = subject.MaMonHoc;
                existing.SoTinChi = subject.SoTinChi;
                existing.GiangVien = subject.GiangVien;
                _db.SaveChanges();
            }
        }

        public void DeleteSubject(int id)
        {
            var subject = _db.MonHoc.FirstOrDefault(s => s.Id == id);
            if (subject != null)
            {
                // ✅ Xóa tất cả câu hỏi thuộc môn học này trước
                var cauHoiLienQuan = _db.CauHoi.Where(c => c.MonHocId == id).ToList();
                if (cauHoiLienQuan.Any())
                    _db.CauHoi.RemoveRange(cauHoiLienQuan);

                // ✅ Xóa tất cả đề thi thuộc môn học này trước
                var deThiLienQuan = _db.DeThi.Where(d => d.MonHocId == id).ToList();
                if (deThiLienQuan.Any())
                    _db.DeThi.RemoveRange(deThiLienQuan);

                _db.MonHoc.Remove(subject);
                _db.SaveChanges();
            }
        }

        public List<MonHoc> SearchSubjects(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
                return GetAllSubjects();

            return _db.MonHoc.Where(s =>
                s.TenMonHoc.Contains(keyword) ||
                s.MaMonHoc.Contains(keyword))
                .OrderByDescending(s => s.CreatedAt).ToList();
        }
    }
}