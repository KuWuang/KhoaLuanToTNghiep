namespace WebsiteSinhDeTuDong.Models
{
    public class Exam
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int SubjectId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Duration { get; set; }
        public int TotalQuestions { get; set; }
        public string Status { get; set; } = "active";
    }
}