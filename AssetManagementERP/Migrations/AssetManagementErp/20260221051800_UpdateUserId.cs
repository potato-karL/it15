using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagementERP.Migrations.AssetManagementErp
{
    /// <inheritdoc />
    public partial class UpdateUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Users",
                table: "Employees");

            migrationBuilder.DropUniqueConstraint(
                name: "UQ__Employee__1788CCADF4BFE70E",
                table: "Employees");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeEmpID",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserID",
                table: "Employees",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_EmployeeEmpID",
                table: "Users",
                column: "EmployeeEmpID");

            migrationBuilder.CreateIndex(
                name: "UQ__Employee__1788CCADF4BFE70E",
                table: "Employees",
                column: "UserID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Employees_EmployeeEmpID",
                table: "Users",
                column: "EmployeeEmpID",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Employees_EmployeeEmpID",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_EmployeeEmpID",
                table: "Users");

            migrationBuilder.DropUniqueConstraint(
                name: "UQ__Employee__1788CCADF4BFE70E",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmployeeEmpID",
                table: "Users");

            migrationBuilder.AlterColumn<int>(
                name: "UserID",
                table: "Employees",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "UQ__Employee__1788CCADF4BFE70E",
                table: "Employees",
                column: "UserID",
                unique: true,
                filter: "[UserID] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Users",
                table: "Employees",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }
    }
}
