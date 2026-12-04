using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group1_WebSerAppDev.Migrations
{
    /// <inheritdoc />
    public partial class AddWeightToWorkoutEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 2,
                column: "Weight",
                value: 45m);

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 4,
                column: "Weight",
                value: 50m);

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "VolumeLifted", "Weight" },
                values: new object[] { 340m, 10m });

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 6,
                column: "Weight",
                value: 20m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 2,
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
                columns: new[] { "VolumeLifted", "Weight" },
                values: new object[] { 660m, 0m });

            migrationBuilder.UpdateData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 6,
                column: "Weight",
                value: 0m);
        }
    }
}
