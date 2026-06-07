using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteSinhDeTuDong.Models
{
    [Table("CauHoi")]
    public class CauHoi
    {
        [Key] public int Id { get; set; }
        [Required] public string NoiDung { get; set; } = "";
        public int MonHocId { get; set; }
        [ForeignKey("MonHocId")] public MonHoc? MonHoc { get; set; }
        [StringLength(20)] public string MucDo { get; set; } = "trungbinh";
        [Required, StringLength(500)] public string DapAnA { get; set; } = "";
        [Required, StringLength(500)] public string DapAnB { get; set; } = "";
        [StringLength(500)] public string? DapAnC { get; set; }
        [StringLength(500)] public string? DapAnD { get; set; }
        [Required, StringLength(1)] public string DapAnDung { get; set; } = "A";
        public string? GiaiThich { get; set; }
        public int? NguoiTaoId { get; set; }
        [ForeignKey("NguoiTaoId")] public NguoiDung? NguoiTao { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}