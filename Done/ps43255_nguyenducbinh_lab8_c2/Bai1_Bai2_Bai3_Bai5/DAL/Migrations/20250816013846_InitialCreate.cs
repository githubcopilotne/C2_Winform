using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    MaNV = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    TenNV = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TenDN = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    VaiTro = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    MatKhau = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.MaNV);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NhanVien");
        }
    }
}
