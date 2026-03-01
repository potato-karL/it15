using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagementERP.Migrations.AssetManagementErp
{
    /// <inheritdoc />
    public partial class AddIsArchivedColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "Employees",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "AssetAssignments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "AssetAssignments");
        }
    }
}
