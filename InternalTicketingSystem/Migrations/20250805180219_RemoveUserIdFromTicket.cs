using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternalTicketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserIdFromTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop Index if it exists
            migrationBuilder.DropIndex(
                name: "IX_Ticket_UserId",
                table: "Ticket");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
            name: "IX_Ticket_UserId",
            table: "Ticket",
            column: "UserId");

        }
    }
}
