using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteSinhDeTuDong.Models
{
    [Table("DeThi_CauHoi")]
    public class DeThiCauHoi
    {
        public int DeThiId { get; set; }
        public int CauHoiId { get; set; }
        public int ThuTu { get; set; } = 1;
        public DeThi? DeThi { get; set; }
        public CauHoi? CauHoi { get; set; }
    }
}