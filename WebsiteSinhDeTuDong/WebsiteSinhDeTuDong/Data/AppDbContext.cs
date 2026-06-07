using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using WebsiteSinhDeTuDong.Models;

namespace WebsiteSinhDeTuDong.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<NguoiDung> NguoiDung { get; set; }
        public DbSet<MonHoc> MonHoc { get; set; }
        public DbSet<DeThi> DeThi { get; set; }
        public DbSet<CauHoi> CauHoi { get; set; }
        public DbSet<DeThiCauHoi> DeThiCauHoi { get; set; }
        public DbSet<BaiThi> BaiThi { get; set; }
        public DbSet<ChiTietBaiThi> ChiTietBaiThi { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DeThiCauHoi>()
                .HasKey(dc => new { dc.DeThiId, dc.CauHoiId });

            modelBuilder.Entity<DeThi>()
                .HasOne(d => d.MonHoc)
                .WithMany()
                .HasForeignKey(d => d.MonHocId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CauHoi>()
                .HasOne(c => c.MonHoc)
                .WithMany()
                .HasForeignKey(c => c.MonHocId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}