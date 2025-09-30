using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KuaforSistemi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingAuditColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SonSayimTarihi",
                table: "Stok",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SonSayimTarihi",
                table: "Stok");
        }
    }
}
