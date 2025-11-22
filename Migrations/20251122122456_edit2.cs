using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fermy_BackEnd.Migrations
{
    /// <inheritdoc />
    public partial class edit2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Features_PermissionId",
                table: "Features");

            migrationBuilder.DropColumn(
                name: "Endpoint",
                table: "Features");

            migrationBuilder.DropColumn(
                name: "Method",
                table: "Features");

            migrationBuilder.AddColumn<int>(
                name: "FeatureId",
                table: "Permissions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UsageLogs_FeatureId",
                table: "UsageLogs",
                column: "FeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_UsageLogs_UserId",
                table: "UsageLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Features_PermissionId",
                table: "Features",
                column: "PermissionId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UsageLogs_Features_FeatureId",
                table: "UsageLogs",
                column: "FeatureId",
                principalTable: "Features",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsageLogs_Users_UserId",
                table: "UsageLogs",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsageLogs_Features_FeatureId",
                table: "UsageLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_UsageLogs_Users_UserId",
                table: "UsageLogs");

            migrationBuilder.DropIndex(
                name: "IX_UsageLogs_FeatureId",
                table: "UsageLogs");

            migrationBuilder.DropIndex(
                name: "IX_UsageLogs_UserId",
                table: "UsageLogs");

            migrationBuilder.DropIndex(
                name: "IX_Features_PermissionId",
                table: "Features");

            migrationBuilder.DropColumn(
                name: "FeatureId",
                table: "Permissions");

            migrationBuilder.AddColumn<string>(
                name: "Endpoint",
                table: "Features",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Method",
                table: "Features",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Features_PermissionId",
                table: "Features",
                column: "PermissionId");
        }
    }
}
