using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScholarsJourney.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddImagePathField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Milestone",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Milestone");
        }
    }
}
