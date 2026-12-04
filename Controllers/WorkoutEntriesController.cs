
using Group1_WebSerAppDev.Data;
using Group1_WebSerAppDev.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Group1_WebSerAppDev.Controllers
{
    public class WorkoutEntriesController : Controller
    {
        private readonly AppDbContext _context;

        public WorkoutEntriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: WorkoutEntries/Create?sessionId=1
        public async Task<IActionResult> Create(int sessionId)
        {
            var sessionExists = await _context.TrainingSessions
                .AnyAsync(s => s.Id == sessionId);

            if (!sessionExists)
                return NotFound();

            var workout = new WorkoutEntry
            {
                TrainingSessionId = sessionId
            };

            return View("~/Views/TrainingSessions/CreateWorkout.cshtml", workout);
        }

        // POST: WorkoutEntries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ExerciseName,Sets,Weight,RPE,Comments")]
            WorkoutEntry workout,
            int sessionId)
        {
            var sessionExists = await _context.TrainingSessions
                .AnyAsync(s => s.Id == sessionId);

            if (!sessionExists)
                return NotFound();

            if (!TryCalculateVolume(workout, out decimal volume))
            {
                ModelState.AddModelError(
                    nameof(workout.Sets),
                    "Enter valid sets separated by commas, e.g. 5,5,5.");
            }

            if (ModelState.IsValid)
            {
                workout.TrainingSessionId = sessionId;
                workout.VolumeLifted = volume;

                _context.WorkoutEntries.Add(workout);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    "Details",
                    "TrainingSessions",
                    new { id = sessionId });
            }

            workout.TrainingSessionId = sessionId;

            return View("~/Views/TrainingSessions/CreateWorkout.cshtml", workout);
        }

        // GET: WorkoutEntries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var workout = await _context.WorkoutEntries
                .FindAsync(id);

            if (workout == null)
                return NotFound();

            return View("~/Views/TrainingSessions/EditWorkout.cshtml", workout);
        }

        // POST: WorkoutEntries/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,ExerciseName,Sets,Weight,RPE,Comments")]
            WorkoutEntry updatedWorkout)
        {
            if (id != updatedWorkout.Id)
                return NotFound();

            var workout = await _context.WorkoutEntries
                .FindAsync(id);

            if (workout == null)
                return NotFound();

            if (!TryCalculateVolume(updatedWorkout, out decimal volume))
            {
                ModelState.AddModelError(
                    nameof(updatedWorkout.Sets),
                    "Enter valid sets separated by commas, e.g. 5,5,5.");
            }

            if (ModelState.IsValid)
            {
                workout.ExerciseName = updatedWorkout.ExerciseName;
                workout.Sets = updatedWorkout.Sets;
                workout.Weight = updatedWorkout.Weight;
                workout.RPE = updatedWorkout.RPE;
                workout.Comments = updatedWorkout.Comments;

                // Recalculate volume automatically
                workout.VolumeLifted = volume;

                await _context.SaveChangesAsync();

                return RedirectToAction(
                    "Details",
                    "TrainingSessions",
                    new { id = workout.TrainingSessionId });
            }

            updatedWorkout.TrainingSessionId = workout.TrainingSessionId;

            return View(
                "~/Views/TrainingSessions/EditWorkout.cshtml",
                updatedWorkout);
        }

        // POST: WorkoutEntries/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var workout = await _context.WorkoutEntries.FindAsync(id);

            if (workout == null)
                return NotFound();

            int sessionId = workout.TrainingSessionId;

            _context.WorkoutEntries.Remove(workout);
            await _context.SaveChangesAsync();

            return RedirectToAction(
                "Details",
                "TrainingSessions",
                new { id = sessionId });
        }

        // Calculate volume from weight and total reps
        private bool TryCalculateVolume(
            WorkoutEntry workout,
            out decimal volume)
        {
            volume = 0;

            if (string.IsNullOrWhiteSpace(workout.Sets))
                return false;

            var setValues = workout.Sets.Split(
                ',',
                StringSplitOptions.TrimEntries);

            if (setValues.Length == 0)
                return false;

            int totalReps = 0;

            foreach (var set in setValues)
            {
                if (!int.TryParse(set, out int reps) || reps < 0)
                    return false;

                totalReps += reps;
            }

            volume = workout.Weight * totalReps;

            return true;
        }
    }
}
