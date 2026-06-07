using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WebsiteSinhDeTuDong.Models
{
    [Table("DeThi")]
    public class DeThi
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(300)]
        public string TenDeThi { get; set; } = string.Empty;
        public int MonHocId { get; set; }
        [ForeignKey("MonHocId")]
        public MonHoc? MonHoc { get; set; }
        [NotMapped]
        public string TenMonHoc => MonHoc?.TenMonHoc ?? string.Empty;
        public int SoCau { get; set; }
        public int ThoiGianPhut { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// "tatca" = tất cả sinh viên làm được
        /// "sinhvien" = chỉ sinh viên được chỉ định
        /// </summary>
        [StringLength(20)]
        public string PhanQuyen { get; set; } = "tatca";
    }
}