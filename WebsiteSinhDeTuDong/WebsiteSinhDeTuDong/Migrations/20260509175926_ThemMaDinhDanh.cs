using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSinhDeTuDong.Migrations
{
    /// <inheritdoc />
    public partial class ThemMaDinhDanh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaDinhDanh",
                table: "NguoiDung",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaDinhDanh",
                table: "NguoiDung");
        }
    }
}
