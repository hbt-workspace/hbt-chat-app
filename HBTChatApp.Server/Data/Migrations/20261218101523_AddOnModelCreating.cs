using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HBTChatApp.Server.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOnModelCreating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SentBy",
                table: "ChatMessages",
                column: "SentBy");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SentTO",
                table: "ChatMessages",
                column: "SentTO");

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessages_Users_SentBy",
                table: "ChatMessages",
                column: "SentBy",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessages_Users_SentTO",
                table: "ChatMessages",
                column: "SentTO",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessages_Users_SentBy",
                table: "ChatMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessages_Users_SentTO",
                table: "ChatMessages");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_SentBy",
                table: "ChatMessages");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_SentTO",
                table: "ChatMessages");
        }
    }
}
