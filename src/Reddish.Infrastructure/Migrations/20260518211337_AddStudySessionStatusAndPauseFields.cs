using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reddish.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStudySessionStatusAndPauseFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PausedAtUtc",
                table: "StudySessions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "StudySessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalPausedMinutes",
                table: "StudySessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PausedAtUtc",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "TotalPausedMinutes",
                table: "StudySessions");
        }
    }
}
