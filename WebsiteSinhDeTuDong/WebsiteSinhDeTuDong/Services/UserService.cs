using Microsoft.EntityFrameworkCore;
using WebsiteSinhDeTuDong.Data;
using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db) { _db = db; }

        public List<NguoiDung> GetAllUsers()
        {
            return _db.NguoiDung.OrderByDescending(u => u.NgayTao).ToList();
        }

        public NguoiDung GetUserById(int id)
        {
            return _db.NguoiDung.FirstOrDefault(u => u.Id == id);
        }

        public void AddUser(NguoiDung user)
        {
            user.NgayTao = DateTime.Now;
            _db.NguoiDung.Add(user);
            _db.SaveChanges();
        }

        public void UpdateUser(NguoiDung user)
        {
            var existing = _db.NguoiDung.FirstOrDefault(u => u.Id == user.Id);
            if (existing != null)
            {
                existing.Email = user.Email;
                existing.HoTen = user.HoTen;
                existing.VaiTro = user.VaiTro;
                existing.IsActive = user.IsActive;
                _db.SaveChanges();
            }
        }

        public void DeleteUser(int id)
        {
            var user = _db.NguoiDung.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _db.NguoiDung.Remove(user);
                _db.SaveChanges();
            }
        }

        public List<NguoiDung> SearchUsers(string keyword, string role)
        {
            var query = _db.NguoiDung.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(u =>
                    u.Email.Contains(keyword) ||
                    u.HoTen.Contains(keyword));

            if (!string.IsNullOrEmpty(role) && role != "Tất cả vai trò")
                query = query.Where(u => u.VaiTro == role);

            return query.OrderByDescending(u => u.NgayTao).ToList();
        }
    }
}