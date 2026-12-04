using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Group1_WebSerAppDev.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime SessionDate { get; set; }
            = DateTime.Today;

        public string? GeneralComments { get; set; }

        public ICollection<WorkoutEntry> Workouts { get; set; }
            = new List<WorkoutEntry>();
    }
}

