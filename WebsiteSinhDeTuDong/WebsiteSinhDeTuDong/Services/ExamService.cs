using WebsiteSinhDeTuDong.Data;
using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Services
{
    public class ExamService : IExamService
    {
        private readonly AppDbContext _db;
        public ExamService(AppDbContext db) { _db = db; }

        public List<DeThi> GetAllExams()
        {
            return _db.DeThi.OrderByDescending(e => e.CreatedAt).ToList();
        }

        public DeThi GetExamById(int id)
        {
            return _db.DeThi.FirstOrDefault(e => e.Id == id);
        }

        public void AddExam(DeThi exam)
        {
            exam.CreatedAt = DateTime.Now;
            _db.DeThi.Add(exam);
            _db.SaveChanges();
        }

        public void UpdateExam(DeThi exam)
        {
            var existing = _db.DeThi.FirstOrDefault(e => e.Id == exam.Id);
            if (existing != null)
            {
                existing.TenDeThi = exam.TenDeThi;
                existing.MonHocId = exam.MonHocId;
                existing.SoCau = exam.SoCau;
                existing.ThoiGianPhut = exam.ThoiGianPhut;
                existing.IsActive = exam.IsActive;
                _db.SaveChanges();
            }
        }

        public void DeleteExam(int id)
        {
            var exam = _db.DeThi.FirstOrDefault(e => e.Id == id);
            if (exam != null)
            {
                _db.DeThi.Remove(exam);
                _db.SaveChanges();
            }
        }

        public List<DeThi> SearchExams(string keyword, int? monHocId)
        {
            var query = _db.DeThi.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(e => e.TenDeThi.Contains(keyword));

            if (monHocId.HasValue)
                query = query.Where(e => e.MonHocId == monHocId.Value);

            return query.OrderByDescending(e => e.CreatedAt).ToList();
        }
    }
}