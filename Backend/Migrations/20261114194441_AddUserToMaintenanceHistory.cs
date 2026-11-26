using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUserToMaintenanceHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangedByName",
                table: "StatusHistories",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ChangedByUserId",
                table: "StatusHistories",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AuthorName",
                table: "Comments",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AuthorUserId",
                table: "Comments",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangedByName",
                table: "StatusHistories");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "StatusHistories");

            migrationBuilder.DropColumn(
                name: "AuthorName",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "AuthorUserId",
                table: "Comments");
        }
    }
}
