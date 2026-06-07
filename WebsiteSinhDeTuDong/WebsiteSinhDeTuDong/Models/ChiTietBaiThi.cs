using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteSinhDeTuDong.Models
{
    [Table("ChiTietBaiThi")]
    public class ChiTietBaiThi
    {
        [Key] public int Id { get; set; }
        public int BaiThiId { get; set; }
        [ForeignKey("BaiThiId")] public BaiThi? BaiThi { get; set; }
        public int CauHoiId { get; set; }
        [ForeignKey("CauHoiId")] public CauHoi? CauHoi { get; set; }
        [StringLength(1)] public string? TraLoi { get; set; }
        public bool? LaDung { get; set; }
    }
}