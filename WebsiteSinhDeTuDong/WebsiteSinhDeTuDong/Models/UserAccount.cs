namespace WebsiteSinhDeTuDong.Models
{
    public class UserAccount
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = ""; // admin | giangvien | sinhvien
        public string HoTen { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}