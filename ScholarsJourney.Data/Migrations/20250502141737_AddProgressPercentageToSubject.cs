using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScholarsJourney.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProgressPercentageToSubject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ProgressPercentage",
                table: "Subject",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProgressPercentage",
                table: "Subject");
        }
    }
}
