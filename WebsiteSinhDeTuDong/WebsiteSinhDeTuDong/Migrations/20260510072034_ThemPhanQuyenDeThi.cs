using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSinhDeTuDong.Migrations
{
    /// <inheritdoc />
    public partial class ThemPhanQuyenDeThi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhanQuyen",
                table: "DeThi",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhanQuyen",
                table: "DeThi");
        }
    }
}
