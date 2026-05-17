using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reddish.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserSettingsFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PrefferedShortBreakMinutes",
                table: "UserSettings",
                newName: "PreferredShortBreakMinutes");

            migrationBuilder.RenameColumn(
                name: "PrefferedPomodoroMinutes",
                table: "UserSettings",
                newName: "PreferredPomodoroMinutes");

            migrationBuilder.AddColumn<int>(
                name: "DailyGoalMinutes",
                table: "UserSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PreferredLongBreakMinutes",
                table: "UserSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "SoundEnabled",
                table: "UserSettings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_UserSettings_UserId",
                table: "UserSettings",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserSettings_Users_UserId",
                table: "UserSettings",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserSettings_Users_UserId",
                table: "UserSettings");

            migrationBuilder.DropIndex(
                name: "IX_UserSettings_UserId",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "DailyGoalMinutes",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "PreferredLongBreakMinutes",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "SoundEnabled",
                table: "UserSettings");

            migrationBuilder.RenameColumn(
                name: "PreferredShortBreakMinutes",
                table: "UserSettings",
                newName: "PrefferedShortBreakMinutes");

            migrationBuilder.RenameColumn(
                name: "PreferredPomodoroMinutes",
                table: "UserSettings",
                newName: "PrefferedPomodoroMinutes");
        }
    }
}
