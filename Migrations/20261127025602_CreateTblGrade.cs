using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentManagement_System.Migrations
{
    /// <inheritdoc />
    public partial class CreateTblGrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tbl_Grade",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EnglishName = table.Column<string>(type: "varchar", maxLength: 50, nullable: false),
                    KhmerName = table.Column<string>(type: "varchar", maxLength: 50, nullable: false),
                    DegreeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Grade", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tbl_Grade_Tbl_Degree_DegreeId",
                        column: x => x.DegreeId,
                        principalTable: "Tbl_Degree",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Grade_DegreeId",
                table: "Tbl_Grade",
                column: "DegreeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tbl_Grade");
        }
    }
}
