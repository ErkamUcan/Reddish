using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reddish.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMonthlyGoalMinutesToSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MonthlyGoalMinutes",
                table: "UserSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MonthlyGoalMinutes",
                table: "UserSettings");
        }
    }
}
