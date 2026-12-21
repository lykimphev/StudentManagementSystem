using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentManagement_System.Migrations
{
    /// <inheritdoc />
    public partial class CreateTblEnrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tbl_Enrollment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    StudentId = table.Column<int>(type: "integer", nullable: false),
                    GradeId = table.Column<int>(type: "integer", nullable: false),
                    PromotionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Enrollment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tbl_Enrollment_Tbl_Grade_GradeId",
                        column: x => x.GradeId,
                        principalTable: "Tbl_Grade",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Enrollment_Tbl_Promotion_PromotionId",
                        column: x => x.PromotionId,
                        principalTable: "Tbl_Promotion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tbl_Enrollment_Tbl_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Tbl_Student",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Enrollment_GradeId",
                table: "Tbl_Enrollment",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Enrollment_PromotionId",
                table: "Tbl_Enrollment",
                column: "PromotionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Enrollment_StudentId",
                table: "Tbl_Enrollment",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tbl_Enrollment");
        }
    }
}
