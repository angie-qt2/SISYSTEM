using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SISYSTEM.Models;

namespace SISYSTEM.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ApplicationDBContext _db;

        public SubjectController(ApplicationDBContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var subjects = await _db.Subjects
                .Include(s => s.Instructor)
                .ToListAsync();
            return View(subjects);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var subject = await _db.Subjects
                .Include(s => s.Instructor)
                .FirstOrDefaultAsync(sub => sub.SubjectId == id);

            if (subject == null) return NotFound();

            return View(subject);
        }

        public IActionResult Create()
        {
            ViewBag.Instructors = _db.Instructors.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject subject)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Instructors = _db.Instructors.ToList();
                return View(subject);
            }

            _db.Add(subject);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var subject = await _db.Subjects.FindAsync(id);
            if (subject == null) return NotFound();

            ViewBag.Instructors = _db.Instructors.ToList();
            return View(subject);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Subject subject)
        {
            if (id != subject.SubjectId) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Instructors = _db.Instructors.ToList();
                return View(subject);
            }

            try
            {
                _db.Update(subject);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SubjectExists(subject.SubjectId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var subject = await _db.Subjects
                .Include(s => s.Instructor)
                .FirstOrDefaultAsync(sub => sub.SubjectId == id);

            if (subject == null) return NotFound();

            return View(subject);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subject = await _db.Subjects.FindAsync(id);
            if (subject != null)
            {
                _db.Subjects.Remove(subject);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SubjectExists(int id)
        {
            return _db.Subjects.Any(e => e.SubjectId == id);
        }
    }
}
