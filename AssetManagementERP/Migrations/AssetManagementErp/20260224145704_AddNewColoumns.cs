using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagementERP.Migrations.AssetManagementErp
{
    /// <inheritdoc />
    public partial class AddNewColoumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CannotBeRepaired",
                table: "Depreciation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "WriteOffDate",
                table: "Depreciation",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WriteOffReason",
                table: "Depreciation",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CannotBeRepaired",
                table: "Depreciation");

            migrationBuilder.DropColumn(
                name: "WriteOffDate",
                table: "Depreciation");

            migrationBuilder.DropColumn(
                name: "WriteOffReason",
                table: "Depreciation");
        }
    }
}
