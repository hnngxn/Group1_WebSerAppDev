using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group1_WebSerAppDev.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkoutWeight : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Weight",
                table: "WorkoutEntries",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 1,
                column: "Weight",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 2,
                column: "Weight",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 3,
                column: "Weight",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 4,
                column: "Weight",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 5,
                column: "Weight",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 6,
                column: "Weight",
                value: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Weight",
                table: "WorkoutEntries");
        }
    }
}
