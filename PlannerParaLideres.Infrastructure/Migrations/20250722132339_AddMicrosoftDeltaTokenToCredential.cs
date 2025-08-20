using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlannerParaLideres.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMicrosoftDeltaTokenToCredential : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MicrosoftDeltaToken",
                table: "MicrosoftCalendarCredentials",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MicrosoftDeltaToken",
                table: "MicrosoftCalendarCredentials");
        }
    }
}
