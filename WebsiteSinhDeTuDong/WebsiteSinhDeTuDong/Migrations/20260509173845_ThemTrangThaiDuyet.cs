using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSinhDeTuDong.Migrations
{
    /// <inheritdoc />
    public partial class ThemTrangThaiDuyet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GhiChuDuyet",
                table: "NguoiDung",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayDuyet",
                table: "NguoiDung",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrangThaiDuyet",
                table: "NguoiDung",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GhiChuDuyet",
                table: "NguoiDung");

            migrationBuilder.DropColumn(
                name: "NgayDuyet",
                table: "NguoiDung");

            migrationBuilder.DropColumn(
                name: "TrangThaiDuyet",
                table: "NguoiDung");
        }
    }
}
