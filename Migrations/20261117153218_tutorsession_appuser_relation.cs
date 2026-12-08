using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceMonitoringSystem.Migrations
{
    /// <inheritdoc />
    public partial class tutorsession_appuser_relation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TutorId",
                table: "tutorSessions",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 255);

            migrationBuilder.CreateIndex(
                name: "IX_tutorSessions_TutorId",
                table: "tutorSessions",
                column: "TutorId");

            migrationBuilder.AddForeignKey(
                name: "FK_tutorSessions_AspNetUsers_TutorId",
                table: "tutorSessions",
                column: "TutorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tutorSessions_AspNetUsers_TutorId",
                table: "tutorSessions");

            migrationBuilder.DropIndex(
                name: "IX_tutorSessions_TutorId",
                table: "tutorSessions");

            migrationBuilder.AlterColumn<int>(
                name: "TutorId",
                table: "tutorSessions",
                type: "integer",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);
        }
    }
}
