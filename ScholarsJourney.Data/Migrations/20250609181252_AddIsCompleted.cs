using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScholarsJourney.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsCompleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "Subject",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<string>(
                name: "AccoladeImagePath",
                table: "Milestone",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.CreateTable(
                name: "Accolade",
                columns: table => new
                {
                    AccoladeID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AwardedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccoladeImagePath = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false
                    ),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accolade", x => x.AccoladeID);
                    table.ForeignKey(
                        name: "FK_Accolade_Subject_SubjectID",
                        column: x => x.SubjectID,
                        principalTable: "Subject",
                        principalColumn: "SubjectID",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Accolade_SubjectID",
                table: "Accolade",
                column: "SubjectID",
                unique: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Accolade");

            migrationBuilder.DropColumn(name: "IsCompleted", table: "Subject");

            migrationBuilder.DropColumn(name: "AccoladeImagePath", table: "Milestone");
        }
    }
}
