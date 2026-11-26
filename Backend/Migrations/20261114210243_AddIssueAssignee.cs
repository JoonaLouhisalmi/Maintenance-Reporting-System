using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddIssueAssignee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedToName",
                table: "Issues",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "AssignedToUserId",
                table: "Issues",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedToName",
                table: "Issues");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "Issues");
        }
    }
}
