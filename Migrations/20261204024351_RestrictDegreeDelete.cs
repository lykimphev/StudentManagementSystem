using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagement_System.Migrations
{
    /// <inheritdoc />
    public partial class RestrictDegreeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tbl_Grade_Tbl_Degree_DegreeId",
                table: "Tbl_Grade");

            migrationBuilder.AddForeignKey(
                name: "FK_Tbl_Grade_Tbl_Degree_DegreeId",
                table: "Tbl_Grade",
                column: "DegreeId",
                principalTable: "Tbl_Degree",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tbl_Grade_Tbl_Degree_DegreeId",
                table: "Tbl_Grade");

            migrationBuilder.AddForeignKey(
                name: "FK_Tbl_Grade_Tbl_Degree_DegreeId",
                table: "Tbl_Grade",
                column: "DegreeId",
                principalTable: "Tbl_Degree",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
