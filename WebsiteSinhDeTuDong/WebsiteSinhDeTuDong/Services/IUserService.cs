using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Services
{
    public interface IUserService
    {
        List<NguoiDung> GetAllUsers();
        NguoiDung GetUserById(int id);
        void AddUser(NguoiDung user);
        void UpdateUser(NguoiDung user);
        void DeleteUser(int id);
        List<NguoiDung> SearchUsers(string keyword, string role);
    }
}