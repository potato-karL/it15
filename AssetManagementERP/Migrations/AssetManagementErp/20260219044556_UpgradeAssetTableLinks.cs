using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagementERP.Migrations.AssetManagementErp
{
    /// <inheritdoc />
    public partial class UpgradeAssetTableLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Assets");

            migrationBuilder.AddColumn<int>(
                name: "CategoryID",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DeptID",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "Assets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LocationID",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Assets_CategoryID",
                table: "Assets",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_DeptID",
                table: "Assets",
                column: "DeptID");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_LocationID",
                table: "Assets",
                column: "LocationID");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Categories_CategoryID",
                table: "Assets",
                column: "CategoryID",
                principalTable: "Categories",
                principalColumn: "CategoryID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Departments_DeptID",
                table: "Assets",
                column: "DeptID",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Locations_LocationID",
                table: "Assets",
                column: "LocationID",
                principalTable: "Locations",
                principalColumn: "LocationID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Categories_CategoryID",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Departments_DeptID",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Locations_LocationID",
                table: "Assets");

            migrationBuilder.DropIndex(
                name: "IX_Assets_CategoryID",
                table: "Assets");

            migrationBuilder.DropIndex(
                name: "IX_Assets_DeptID",
                table: "Assets");

            migrationBuilder.DropIndex(
                name: "IX_Assets_LocationID",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "CategoryID",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "DeptID",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "LocationID",
                table: "Assets");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Assets",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");
        }
    }
}
