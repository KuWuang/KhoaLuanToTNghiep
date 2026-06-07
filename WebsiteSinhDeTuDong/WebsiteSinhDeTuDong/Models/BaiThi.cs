using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteSinhDeTuDong.Models
{
    [Table("BaiThi")]
    public class BaiThi
    {
        [Key] public int Id { get; set; }
        public int SinhVienId { get; set; }
        [ForeignKey("SinhVienId")] public NguoiDung? SinhVien { get; set; }
        public int DeThiId { get; set; }
        [ForeignKey("DeThiId")] public DeThi? DeThi { get; set; }
        public DateTime ThoiGianBatDau { get; set; } = DateTime.Now;
        public DateTime? ThoiGianNop { get; set; }
        public double? DiemSo { get; set; }
        public int SoCauDung { get; set; } = 0;
        [StringLength(20)] public string TrangThai { get; set; } = "danglamthi";
    }
}