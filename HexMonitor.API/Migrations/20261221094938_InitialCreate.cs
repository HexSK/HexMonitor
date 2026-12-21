using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HexMonitor.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Metrics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Timestamp = table.Column<string>(type: "TEXT", nullable: false),
                    Hostname = table.Column<string>(type: "TEXT", nullable: false),
                    OS = table.Column<string>(type: "TEXT", nullable: false),
                    CpuCores = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalMemory = table.Column<long>(type: "INTEGER", nullable: false),
                    AvailableMemory = table.Column<long>(type: "INTEGER", nullable: false),
                    TotalDisks = table.Column<string>(type: "TEXT", nullable: false),
                    UsedDisks = table.Column<string>(type: "TEXT", nullable: false),
                    IdleCpu = table.Column<long>(type: "INTEGER", nullable: false),
                    TotalCpu = table.Column<long>(type: "INTEGER", nullable: false),
                    CpuUsage = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Metrics", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Metrics");
        }
    }
}
