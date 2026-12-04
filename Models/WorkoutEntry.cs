using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Group1_WebSerAppDev.Models
{
    public class WorkoutEntry
    {
        public int Id { get; set; }

        public int TrainingSessionId { get; set; }

        public TrainingSession? TrainingSession { get; set; }

        [Required]
        [StringLength(100)]
        public string ExerciseName { get; set; } = "";

        // Example: "5,5,5,5,5"
        [Required]
        public string Sets { get; set; } = "";

        // Weight used for each rep, in pounds
        [Range(0, double.MaxValue)]
        public decimal Weight { get; set; }

        [Range(0, 10)]
        public decimal? RPE { get; set; }

        [Range(0, double.MaxValue)]
        public decimal VolumeLifted { get; set; }

        public string? Comments { get; set; }
    }
}
