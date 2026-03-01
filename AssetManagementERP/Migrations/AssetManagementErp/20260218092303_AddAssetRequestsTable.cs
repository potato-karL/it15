using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagementERP.Migrations.AssetManagementErp
{
    /// <inheritdoc />
    public partial class AddAssetRequestsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DamageReports_Assets_AssetId",
                table: "DamageReports");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetRequests",
                table: "AssetRequests");

            migrationBuilder.RenameTable(
                name: "AssetRequests",
                newName: "AssetRequest");

            migrationBuilder.RenameColumn(
                name: "ReportedByUserId",
                table: "DamageReports",
                newName: "ReportedByUserID");

            migrationBuilder.RenameColumn(
                name: "AssetId",
                table: "DamageReports",
                newName: "AssetID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "DamageReports",
                newName: "ID");

            //migrationBuilder.RenameIndex(
            //    name: "IX_DamageReports_AssetId",
            //    table: "DamageReports",
            //    newName: "IX_DamageReports_AssetID");

            migrationBuilder.RenameColumn(
                name: "ReviewedByUserId",
                table: "AssetRequest",
                newName: "ReviewedByUserID");

            migrationBuilder.RenameColumn(
                name: "RequestedByUserId",
                table: "AssetRequest",
                newName: "RequestedByUserID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "AssetRequest",
                newName: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetRequest",
                table: "AssetRequest",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_DamageReports_Assets_AssetID",
                table: "DamageReports",
                column: "AssetID",
                principalTable: "Assets",
                principalColumn: "AssetID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DamageReports_Assets_AssetID",
                table: "DamageReports");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetRequest",
                table: "AssetRequest");

            migrationBuilder.RenameTable(
                name: "AssetRequest",
                newName: "AssetRequests");

            migrationBuilder.RenameColumn(
                name: "ReportedByUserID",
                table: "DamageReports",
                newName: "ReportedByUserId");

            migrationBuilder.RenameColumn(
                name: "AssetID",
                table: "DamageReports",
                newName: "AssetId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "DamageReports",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_DamageReports_AssetID",
                table: "DamageReports",
                newName: "IX_DamageReports_AssetId");

            migrationBuilder.RenameColumn(
                name: "ReviewedByUserID",
                table: "AssetRequests",
                newName: "ReviewedByUserId");

            migrationBuilder.RenameColumn(
                name: "RequestedByUserID",
                table: "AssetRequests",
                newName: "RequestedByUserId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "AssetRequests",
                newName: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetRequests",
                table: "AssetRequests",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DamageReports_Assets_AssetId",
                table: "DamageReports",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "AssetID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
