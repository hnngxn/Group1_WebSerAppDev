using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Group1_WebSerAppDev.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkoutSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TrainingSessions",
                columns: new[] { "Id", "GeneralComments", "SessionDate" },
                values: new object[,]
                {
                    { 1, "First cardio and strength training session.", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Focused on upper body strength.", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "WorkoutEntries",
                columns: new[] { "Id", "Comments", "ExerciseName", "RPE", "Sets", "TrainingSessionId", "VolumeLifted" },
                values: new object[,]
                {
                    { 1, "20 minutes of running.", "Running", 7m, "1", 1, 0m },
                    { 2, "Three sets of 10 reps.", "Squats", 8m, "10,10,10", 1, 1350m },
                    { 3, "Three 30-second holds.", "Plank", 6m, "30,30,30", 1, 0m },
                    { 4, "Upper body workout.", "Bench Press", 8m, "10,8,8", 2, 1300m },
                    { 5, "Dumbbell curls.", "Bicep Curls", 7m, "12,12,10", 2, 660m },
                    { 6, "Dumbbell shoulder press.", "Shoulder Press", 8m, "10,10,8", 2, 560m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "WorkoutEntries",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
