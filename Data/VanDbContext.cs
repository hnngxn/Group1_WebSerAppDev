using Microsoft.EntityFrameworkCore;
using Group1_WebSerAppDev.Models;

namespace Group1_WebSerAppDev.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TrainingSession> TrainingSessions { get; set; }

        public DbSet<WorkoutEntry> WorkoutEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TrainingSession>()
                .HasMany(s => s.Workouts)
                .WithOne(w => w.TrainingSession)
                .HasForeignKey(w => w.TrainingSessionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
