using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IP_G04_API.Migrations
{
    /// <inheritdoc />
    public partial class TrackingOrderRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trackings_Users_ApproverId",
                table: "Trackings");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Trackings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Trackings_UserId",
                table: "Trackings",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trackings_Users_ApproverId",
                table: "Trackings",
                column: "ApproverId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trackings_Users_UserId",
                table: "Trackings",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trackings_Users_ApproverId",
                table: "Trackings");

            migrationBuilder.DropForeignKey(
                name: "FK_Trackings_Users_UserId",
                table: "Trackings");

            migrationBuilder.DropIndex(
                name: "IX_Trackings_UserId",
                table: "Trackings");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Trackings");

            migrationBuilder.AddForeignKey(
                name: "FK_Trackings_Users_ApproverId",
                table: "Trackings",
                column: "ApproverId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
