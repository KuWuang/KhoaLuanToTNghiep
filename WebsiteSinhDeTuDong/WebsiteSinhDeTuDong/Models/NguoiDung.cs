using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteSinhDeTuDong.Models
{
    [Table("NguoiDung")]
    public class NguoiDung
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Email { get; set; } = "";

        [Required, StringLength(256)]
        public string MatKhau { get; set; } = "";

        [Required, StringLength(200)]
        public string HoTen { get; set; } = "";

        [Required, StringLength(20)]
        public string VaiTro { get; set; } = "sinhvien";

        /// <summary>
        /// false = chưa kích hoạt (chờ duyệt / bị khóa)
        /// true  = đang hoạt động bình thường
        /// </summary>
        [StringLength(50)]
        public string? MaDinhDanh { get; set; }
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Trạng thái xét duyệt tài khoản:
        ///   "cho_duyet"  = vừa đăng ký, chờ admin duyệt
        ///   "da_duyet"   = đã được duyệt, đang hoạt động
        ///   "tu_choi"    = bị từ chối
        ///   "bi_khoa"    = bị admin khóa sau khi đã duyệt
        /// </summary>
        [StringLength(20)]
        public string TrangThaiDuyet { get; set; } = "da_duyet";
        // Mặc định "da_duyet" để các tài khoản Admin/GiangVien tạo tay vẫn hoạt động bình thường

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public DateTime? NgayDuyet { get; set; }

        [StringLength(200)]
        public string? GhiChuDuyet { get; set; }
    }
}