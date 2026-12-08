using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessControlApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAccessRulesDbSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessRule_AccessGroups_AccessGroupId",
                table: "AccessRule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccessRule",
                table: "AccessRule");

            migrationBuilder.RenameTable(
                name: "AccessRule",
                newName: "AccessRules");

            migrationBuilder.RenameIndex(
                name: "IX_AccessRule_AccessGroupId",
                table: "AccessRules",
                newName: "IX_AccessRules_AccessGroupId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccessRules",
                table: "AccessRules",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccessRules_AccessGroups_AccessGroupId",
                table: "AccessRules",
                column: "AccessGroupId",
                principalTable: "AccessGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessRules_AccessGroups_AccessGroupId",
                table: "AccessRules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccessRules",
                table: "AccessRules");

            migrationBuilder.RenameTable(
                name: "AccessRules",
                newName: "AccessRule");

            migrationBuilder.RenameIndex(
                name: "IX_AccessRules_AccessGroupId",
                table: "AccessRule",
                newName: "IX_AccessRule_AccessGroupId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccessRule",
                table: "AccessRule",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccessRule_AccessGroups_AccessGroupId",
                table: "AccessRule",
                column: "AccessGroupId",
                principalTable: "AccessGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
