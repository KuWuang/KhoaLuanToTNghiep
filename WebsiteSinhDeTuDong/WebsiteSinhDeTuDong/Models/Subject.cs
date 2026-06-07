namespace WebsiteSinhDeTuDong.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public int Credits { get; set; }
        public string Instructor { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}