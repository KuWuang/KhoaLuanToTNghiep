using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Services
{
    public interface IExamService
    {
        List<DeThi> GetAllExams();
        DeThi GetExamById(int id);
        void AddExam(DeThi exam);
        void UpdateExam(DeThi exam);
        void DeleteExam(int id);
        List<DeThi> SearchExams(string keyword, int? monHocId);
    }
}