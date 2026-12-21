using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentManagement_System.Migrations
{
    /// <inheritdoc />
    public partial class CreateRemainingTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tbl_StudentGroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GroupId = table.Column<int>(type: "integer", nullable: false),
                    StudentId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_StudentGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tbl_StudentGroup_Tbl_Group_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Tbl_Group",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_StudentGroup_Tbl_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Tbl_Student",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_SubjectGroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "varchar", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_SubjectGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Subject",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SubjectGroupId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "varchar", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Subject", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tbl_Subject_Tbl_SubjectGroup_SubjectGroupId",
                        column: x => x.SubjectGroupId,
                        principalTable: "Tbl_SubjectGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Score",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SemesterId = table.Column<int>(type: "integer", nullable: false),
                    Month = table.Column<string>(type: "varchar", maxLength: 30, nullable: false),
                    StudentGroupId = table.Column<int>(type: "integer", nullable: false),
                    Total = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    SubjectId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Score", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tbl_Score_Tbl_Semester_SemesterId",
                        column: x => x.SemesterId,
                        principalTable: "Tbl_Semester",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Score_Tbl_StudentGroup_StudentGroupId",
                        column: x => x.StudentGroupId,
                        principalTable: "Tbl_StudentGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Score_Tbl_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Tbl_Subject",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Score_SemesterId",
                table: "Tbl_Score",
                column: "SemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Score_StudentGroupId",
                table: "Tbl_Score",
                column: "StudentGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Score_SubjectId",
                table: "Tbl_Score",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_StudentGroup_GroupId",
                table: "Tbl_StudentGroup",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_StudentGroup_StudentId",
                table: "Tbl_StudentGroup",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Subject_SubjectGroupId",
                table: "Tbl_Subject",
                column: "SubjectGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tbl_Score");

            migrationBuilder.DropTable(
                name: "Tbl_StudentGroup");

            migrationBuilder.DropTable(
                name: "Tbl_Subject");

            migrationBuilder.DropTable(
                name: "Tbl_SubjectGroup");
        }
    }
}
