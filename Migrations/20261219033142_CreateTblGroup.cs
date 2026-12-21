using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentManagement_System.Migrations
{
    /// <inheritdoc />
    public partial class CreateTblGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tbl_Group",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "varchar", maxLength: 50, nullable: false),
                    SemesterId = table.Column<int>(type: "integer", nullable: false),
                    TeacherId = table.Column<int>(type: "integer", nullable: false),
                    StudyTimeId = table.Column<int>(type: "integer", nullable: false),
                    RoomId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Group", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tbl_Group_Tbl_Room_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Tbl_Room",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Group_Tbl_Semester_SemesterId",
                        column: x => x.SemesterId,
                        principalTable: "Tbl_Semester",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Group_Tbl_StudyTime_StudyTimeId",
                        column: x => x.StudyTimeId,
                        principalTable: "Tbl_StudyTime",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Group_Tbl_Teacher_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Tbl_Teacher",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Group_RoomId",
                table: "Tbl_Group",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Group_SemesterId",
                table: "Tbl_Group",
                column: "SemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Group_StudyTimeId",
                table: "Tbl_Group",
                column: "StudyTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Group_TeacherId",
                table: "Tbl_Group",
                column: "TeacherId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tbl_Group");
        }
    }
}
