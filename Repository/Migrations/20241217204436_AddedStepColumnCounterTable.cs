using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repository.Migrations
{
    public partial class AddedStepColumnCounterTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "addStart",
                table: "Counters",
                newName: "AddStart");

            migrationBuilder.RenameColumn(
                name: "addEnd",
                table: "Counters",
                newName: "AddEnd");

            migrationBuilder.AddColumn<int>(
                name: "Step",
                table: "Counters",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Step",
                table: "Counters");

            migrationBuilder.RenameColumn(
                name: "AddStart",
                table: "Counters",
                newName: "addStart");

            migrationBuilder.RenameColumn(
                name: "AddEnd",
                table: "Counters",
                newName: "addEnd");
        }
    }
}
