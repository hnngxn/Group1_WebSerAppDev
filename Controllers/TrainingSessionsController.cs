
using Group1_WebSerAppDev.Data;
using Group1_WebSerAppDev.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Group1_WebSerAppDev.Controllers
{
    public class TrainingSessionsController : Controller
    {
        private readonly AppDbContext _context;

        public TrainingSessionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TrainingSessions
        public async Task<IActionResult> Index()
        {
            var sessions = await _context.TrainingSessions
                .OrderByDescending(s => s.SessionDate)
                .ToListAsync();

            return View("~/Views/TrainingSessions/Index.cshtml", sessions);
        }

        // GET: TrainingSessions/Create
        public IActionResult Create()
        {
            var session = new TrainingSession
            {
                SessionDate = DateTime.Today
            };

            return View("~/Views/TrainingSessions/TrainingSessions.cshtml", session);
        }

        // POST: TrainingSessions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingSession session)
        {
            if (ModelState.IsValid)
            {
                _context.TrainingSessions.Add(session);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/TrainingSessions/TrainingSessions.cshtml", session);
        }

        // GET: TrainingSessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var session = await _context.TrainingSessions
                .FindAsync(id);

            if (session == null)
                return NotFound();

            return View("~/Views/TrainingSessions/EditTrainingSession.cshtml", session);
        }

        // POST: TrainingSessions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,SessionDate,GeneralComments")]
            TrainingSession updatedSession)
        {
            if (id != updatedSession.Id)
                return NotFound();

            var session = await _context.TrainingSessions
                .FindAsync(id);

            if (session == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                session.SessionDate = updatedSession.SessionDate;
                session.GeneralComments = updatedSession.GeneralComments;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(
                "~/Views/TrainingSessions/EditTrainingSession.cshtml",
                updatedSession);
        }

        // GET: TrainingSessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var session = await _context.TrainingSessions
                .Include(s => s.Workouts)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
                return NotFound();

            return View("~/Views/TrainingSessions/Sessions.cshtml", session);
        }

        // POST: TrainingSessions/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var session = await _context.TrainingSessions
                .FindAsync(id);

            if (session == null)
                return NotFound();

            _context.TrainingSessions.Remove(session);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
