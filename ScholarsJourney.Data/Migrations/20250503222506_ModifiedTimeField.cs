using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScholarsJourney.Data.Migrations
{
    /// <inheritdoc />
    public partial class ModifiedTimeField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProgressPercentage",
                table: "Subject");

            migrationBuilder.DropColumn(
                name: "Time",
                table: "Session");

            migrationBuilder.AddColumn<long>(
                name: "TimeInSeconds",
                table: "Session",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<int>(
                name: "Time",
                table: "Milestone",
                type: "int",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TimeInSeconds",
                table: "Session");

            migrationBuilder.AddColumn<double>(
                name: "ProgressPercentage",
                table: "Subject",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "Time",
                table: "Session",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "Time",
                table: "Milestone",
                type: "time",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
