using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Services
{
    public interface ISubjectService
    {
        List<MonHoc> GetAllSubjects();
        MonHoc GetSubjectById(int id);
        void AddSubject(MonHoc subject);
        void UpdateSubject(MonHoc subject);
        void DeleteSubject(int id);
        List<MonHoc> SearchSubjects(string keyword);
    }
}