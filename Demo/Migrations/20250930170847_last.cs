using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class last : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_EmployeesTable_DeptManagerId",
                schema: "Sales",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCar_EmployeesTable_EmployeeId",
                table: "EmployeeCar");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeProject_EmployeesTable_EmployeeId",
                table: "EmployeeProject");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeesTable_Departments_DepartmentId",
                table: "EmployeesTable");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeesTable",
                table: "EmployeesTable");

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 50);

            migrationBuilder.RenameTable(
                name: "Departments",
                schema: "Sales",
                newName: "Departments");

            migrationBuilder.RenameTable(
                name: "EmployeesTable",
                newName: "Employees");

            migrationBuilder.RenameColumn(
                name: "EmployeeName",
                table: "Employees",
                newName: "EmpName");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeesTable_DepartmentId",
                table: "Employees",
                newName: "IX_Employees_DepartmentId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salary",
                table: "Employees",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "EmpId",
                table: "Employees",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "10, 10");

            migrationBuilder.AlterColumn<string>(
                name: "EmpName",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employees",
                table: "Employees",
                column: "EmpId");

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 20,
                columns: new[] { "DateOfCreation", "DepartmentName" },
                values: new object[] { new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "IT" });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DeptId", "DateOfCreation", "DeptManagerId", "DepartmentName" },
                values: new object[] { 10, new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "HR" });

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Employees_DeptManagerId",
                table: "Departments",
                column: "DeptManagerId",
                principalTable: "Employees",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCar_Employees_EmployeeId",
                table: "EmployeeCar",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeProject_Employees_EmployeeId",
                table: "EmployeeProject",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_DepartmentId",
                table: "Employees",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DeptId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Employees_DeptManagerId",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCar_Employees_EmployeeId",
                table: "EmployeeCar");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeProject_Employees_EmployeeId",
                table: "EmployeeProject");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_DepartmentId",
                table: "Employees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employees",
                table: "Employees");

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 10);

            migrationBuilder.EnsureSchema(
                name: "Sales");

            migrationBuilder.RenameTable(
                name: "Departments",
                newName: "Departments",
                newSchema: "Sales");

            migrationBuilder.RenameTable(
                name: "Employees",
                newName: "EmployeesTable");

            migrationBuilder.RenameColumn(
                name: "EmpName",
                table: "EmployeesTable",
                newName: "EmployeeName");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_DepartmentId",
                table: "EmployeesTable",
                newName: "IX_EmployeesTable_DepartmentId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salary",
                table: "EmployeesTable",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "EmpId",
                table: "EmployeesTable",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "10, 10")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeName",
                table: "EmployeesTable",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeesTable",
                table: "EmployeesTable",
                column: "EmpId");

            migrationBuilder.UpdateData(
                schema: "Sales",
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 20,
                columns: new[] { "DateOfCreation", "DepartmentName" },
                values: new object[] { new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR" });

            migrationBuilder.InsertData(
                schema: "Sales",
                table: "Departments",
                columns: new[] { "DeptId", "DateOfCreation", "DeptManagerId", "DepartmentName" },
                values: new object[] { 50, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "IT" });

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_EmployeesTable_DeptManagerId",
                schema: "Sales",
                table: "Departments",
                column: "DeptManagerId",
                principalTable: "EmployeesTable",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCar_EmployeesTable_EmployeeId",
                table: "EmployeeCar",
                column: "EmployeeId",
                principalTable: "EmployeesTable",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeProject_EmployeesTable_EmployeeId",
                table: "EmployeeProject",
                column: "EmployeeId",
                principalTable: "EmployeesTable",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeesTable_Departments_DepartmentId",
                table: "EmployeesTable",
                column: "DepartmentId",
                principalSchema: "Sales",
                principalTable: "Departments",
                principalColumn: "DeptId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
