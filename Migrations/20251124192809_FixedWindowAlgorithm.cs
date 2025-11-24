using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fermy_BackEnd.Migrations
{
    /// <inheritdoc />
    public partial class FixedWindowAlgorithm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxUsagePerMonth",
                table: "PlanFeature");

            migrationBuilder.AddColumn<int>(
                name: "UsageLimit",
                table: "PlanFeature",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsageWindowInDays",
                table: "PlanFeature",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsageLimit",
                table: "PlanFeature");

            migrationBuilder.DropColumn(
                name: "UsageWindowInDays",
                table: "PlanFeature");

            migrationBuilder.AddColumn<int>(
                name: "MaxUsagePerMonth",
                table: "PlanFeature",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
