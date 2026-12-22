using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OwnerIdRename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Token",
                table: "Replies",
                newName: "OwnerId");

            migrationBuilder.RenameColumn(
                name: "Token",
                table: "Reactions",
                newName: "OwnerId");

            migrationBuilder.RenameColumn(
                name: "Token",
                table: "Comments",
                newName: "OwnerId");

            migrationBuilder.RenameColumn(
                name: "Token",
                table: "CommentReactions",
                newName: "OwnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "Replies",
                newName: "Token");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "Reactions",
                newName: "Token");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "Comments",
                newName: "Token");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "CommentReactions",
                newName: "Token");
        }
    }
}
