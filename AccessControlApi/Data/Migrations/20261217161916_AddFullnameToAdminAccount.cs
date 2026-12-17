using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessControlApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFullnameToAdminAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Fullname",
                table: "AdminAccounts",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fullname",
                table: "AdminAccounts");
        }
    }
}
