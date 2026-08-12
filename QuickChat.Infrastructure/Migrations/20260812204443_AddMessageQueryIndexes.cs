using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuickChat.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageQueryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Messages_RoomId",
                table: "Messages");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_RoomId_SentAt",
                table: "Messages",
                columns: new[] { "RoomId", "SentAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_RoomId_UserId_SentAt",
                table: "Messages",
                columns: new[] { "RoomId", "UserId", "SentAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Messages_RoomId_SentAt",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_RoomId_UserId_SentAt",
                table: "Messages");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_RoomId",
                table: "Messages",
                column: "RoomId");
        }
    }
}
