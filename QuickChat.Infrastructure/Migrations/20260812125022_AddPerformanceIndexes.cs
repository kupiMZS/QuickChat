using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuickChat.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Index for message history queries (RoomId + SentAt)
            migrationBuilder.CreateIndex(
                name: "IX_Messages_RoomId_SentAt",
                table: "Messages",
                columns: new[] { "RoomId", "SentAt" },
                descending: new[] { false, true });

            // Index for user-room membership queries
            migrationBuilder.CreateIndex(
                name: "IX_UserRooms_UserId_RoomId",
                table: "UserRooms",
                columns: new[] { "UserId", "RoomId" });

            // Index for unread message counts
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
                name: "IX_UserRooms_UserId_RoomId",
                table: "UserRooms");

            migrationBuilder.DropIndex(
                name: "IX_Messages_RoomId_UserId_SentAt",
                table: "Messages");
        }
    }
}