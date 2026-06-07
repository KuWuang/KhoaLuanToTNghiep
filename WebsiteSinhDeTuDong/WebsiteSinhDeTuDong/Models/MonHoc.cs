using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteSinhDeTuDong.Models
{
    [Table("MonHoc")]
    public class MonHoc
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string MaMonHoc { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string TenMonHoc { get; set; } = string.Empty;

        public int SoTinChi { get; set; } = 3;

        [StringLength(200)]
        public string? GiangVien { get; set; }

        [StringLength(500)]
        public string? MoTa { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}