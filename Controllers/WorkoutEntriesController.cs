using Group1_WebSerAppDev.Data;
using Group1_WebSerAppDev.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Group1_WebSerAppDev.Controllers
{
    public class WorkoutEntriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkoutEntriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: WorkoutEntries/Create?sessionId=1
        public IActionResult Create(int sessionId)
        {
            ViewBag.SessionId = sessionId;
            return View();
        }

        // POST: WorkoutEntries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ExerciseName,Sets,RPE,VolumeLifted,Comments")]
            WorkoutEntry workout,
            int sessionId)
        {
            var sessionExists = await _context.TrainingSessions
                .AnyAsync(s => s.Id == sessionId);

            if (!sessionExists)
                return NotFound();

            if (ModelState.IsValid)
            {
                workout.TrainingSessionId = sessionId;

                _context.WorkoutEntries.Add(workout);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    "Details",
                    "TrainingSessions",
                    new { id = sessionId });
            }

            ViewBag.SessionId = sessionId;
            return View(workout);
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
    }
}
