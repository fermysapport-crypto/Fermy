using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fermy_BackEnd.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanDatesToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PlanEndDate",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlanStartDate",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Plans",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "PlanEndDate",
                table: "Companies",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlanStartDate",
                table: "Companies",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlanEndDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PlanStartDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Plans");

            migrationBuilder.DropColumn(
                name: "PlanEndDate",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "PlanStartDate",
                table: "Companies");
        }
    }
}
