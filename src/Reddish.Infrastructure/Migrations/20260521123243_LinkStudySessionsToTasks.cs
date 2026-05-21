using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reddish.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LinkStudySessionsToTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TaskItemId",
                table: "StudySessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudySessions_TaskItemId",
                table: "StudySessions",
                column: "TaskItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudySessions_TaskItems_TaskItemId",
                table: "StudySessions",
                column: "TaskItemId",
                principalTable: "TaskItems",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudySessions_TaskItems_TaskItemId",
                table: "StudySessions");

            migrationBuilder.DropIndex(
                name: "IX_StudySessions_TaskItemId",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "TaskItemId",
                table: "StudySessions");
        }
    }
}
