using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlannerParaLideres.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSyncTokenToGoogleCredential : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SyncToken",
                table: "GoogleCalendarCredentials",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SyncToken",
                table: "GoogleCalendarCredentials");
        }
    }
}
