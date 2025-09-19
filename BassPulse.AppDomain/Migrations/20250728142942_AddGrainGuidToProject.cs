using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BassPulse.AppDomain.Migrations
{
    /// <inheritdoc />
    public partial class AddGrainGuidToProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProjectId",
                table: "AudioProjects",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "AudioProjects");
        }
    }
}
