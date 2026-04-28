using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SISYSTEM.Models;

namespace SISYSTEM.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly ApplicationDBContext _db;

        public EnrollmentController(ApplicationDBContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var enrollments = await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Subject)
                .ToListAsync();
            return View(enrollments);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Subject)
                .FirstOrDefaultAsync(e => e.EnrollmentId == id);

            if (enrollment == null) return NotFound();

            return View(enrollment);
        }

        public IActionResult Create()
        {
            ViewBag.Students = _db.Students.ToList();
            ViewBag.Subjects = _db.Subjects.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Enrollment enrollment)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = _db.Students.ToList();
                ViewBag.Subjects = _db.Subjects.ToList();
                return View(enrollment);
            }

            _db.Add(enrollment);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _db.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();

            ViewBag.Students = _db.Students.ToList();
            ViewBag.Subjects = _db.Subjects.ToList();
            return View(enrollment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Enrollment enrollment)
        {
            if (id != enrollment.EnrollmentId) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Students = _db.Students.ToList();
                ViewBag.Subjects = _db.Subjects.ToList();
                return View(enrollment);
            }

            try
            {
                _db.Update(enrollment);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EnrollmentExists(enrollment.EnrollmentId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Subject)
                .FirstOrDefaultAsync(e => e.EnrollmentId == id);

            if (enrollment == null) return NotFound();

            return View(enrollment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enrollment = await _db.Enrollments.FindAsync(id);
            if (enrollment != null)
            {
                _db.Enrollments.Remove(enrollment);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EnrollmentExists(int id)
        {
            return _db.Enrollments.Any(e => e.EnrollmentId == id);
        }
    }
}
