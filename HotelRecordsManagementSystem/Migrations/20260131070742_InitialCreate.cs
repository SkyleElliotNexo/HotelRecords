using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelRecordsManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Customer_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CFName = table.Column<string>(type: "varchar(50)", nullable: false),
                    CLName = table.Column<string>(type: "varchar(50)", nullable: false),
                    Email = table.Column<string>(type: "varchar(50)", nullable: false),
                    Number = table.Column<string>(type: "varchar(11)", nullable: false),
                    Check_In = table.Column<DateTime>(type: "datetime", nullable: false),
                    Check_Out = table.Column<DateTime>(type: "datetime", nullable: false),
                    Room_Number = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Customer_ID);
                });

            migrationBuilder.CreateTable(
                name: "Hotel_Departments",
                columns: table => new
                {
                    Department_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentName = table.Column<string>(type: "varchar(50)", nullable: false),
                    Description = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotel_Departments", x => x.Department_ID);
                });

            migrationBuilder.CreateTable(
                name: "Hotel_Employees",
                columns: table => new
                {
                    Employee_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CFname = table.Column<string>(type: "varchar(50)", nullable: false),
                    CLName = table.Column<string>(type: "varchar(50)", nullable: false),
                    EmployeeAge = table.Column<int>(type: "int", nullable: false),
                    EmployeeGender = table.Column<string>(type: "varchar(10)", nullable: false),
                    Department = table.Column<int>(type: "int", nullable: false),
                    Hired_Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotel_Employees", x => x.Employee_ID);
                });

            migrationBuilder.CreateTable(
                name: "Hotel_Rooms",
                columns: table => new
                {
                    Room_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomNumber = table.Column<int>(type: "int", nullable: false),
                    OccupationStatus = table.Column<string>(type: "varchar(15)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotel_Rooms", x => x.Room_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Hotel_Departments");

            migrationBuilder.DropTable(
                name: "Hotel_Employees");

            migrationBuilder.DropTable(
                name: "Hotel_Rooms");
        }
    }
}
