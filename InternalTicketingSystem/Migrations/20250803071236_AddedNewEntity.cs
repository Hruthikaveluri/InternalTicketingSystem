using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternalTicketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddedNewEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_UserDetails_AssigneeId",
                table: "Ticket");

            migrationBuilder.DropColumn(
                name: "TeamName",
                table: "UserDetails");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "UserDetails",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "UserDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Ticket",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "teams",
                columns: table => new
                {
                    TeamId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teams", x => x.TeamId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserDetails_Name",
                table: "UserDetails",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserDetails_TeamId",
                table: "UserDetails",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Ticket_UserId",
                table: "Ticket",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_UserDetails_AssigneeId",
                table: "Ticket",
                column: "AssigneeId",
                principalTable: "UserDetails",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_UserDetails_UserId",
                table: "Ticket",
                column: "UserId",
                principalTable: "UserDetails",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserDetails_teams_TeamId",
                table: "UserDetails",
                column: "TeamId",
                principalTable: "teams",
                principalColumn: "TeamId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_UserDetails_AssigneeId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_UserDetails_UserId",
                table: "Ticket");

            migrationBuilder.DropForeignKey(
                name: "FK_UserDetails_teams_TeamId",
                table: "UserDetails");

            migrationBuilder.DropTable(
                name: "teams");

            migrationBuilder.DropIndex(
                name: "IX_UserDetails_Name",
                table: "UserDetails");

            migrationBuilder.DropIndex(
                name: "IX_UserDetails_TeamId",
                table: "UserDetails");

            migrationBuilder.DropIndex(
                name: "IX_Ticket_UserId",
                table: "Ticket");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "UserDetails");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Ticket");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "UserDetails",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "TeamName",
                table: "UserDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_UserDetails_AssigneeId",
                table: "Ticket",
                column: "AssigneeId",
                principalTable: "UserDetails",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
