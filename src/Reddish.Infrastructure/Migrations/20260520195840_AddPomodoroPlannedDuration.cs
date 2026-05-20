using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reddish.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPomodoroPlannedDuration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CompletedPomodoro",
                table: "StudySessions",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PlannedDurationMinutes",
                table: "StudySessions",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedPomodoro",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "PlannedDurationMinutes",
                table: "StudySessions");
        }
    }
}
