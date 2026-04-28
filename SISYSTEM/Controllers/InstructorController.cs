using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SISYSTEM.Models;

namespace SISYSTEM.Controllers
{
    public class InstructorController : Controller
    {
        private readonly ApplicationDBContext _db;

        public InstructorController(ApplicationDBContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var instructors = await _db.Instructors
                .Include(i => i.Department)
                .ToListAsync();
            return View(instructors);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var instructor = await _db.Instructors
                .Include(i => i.Department)
                .FirstOrDefaultAsync(i => i.InstructorId == id);

            if (instructor == null) return NotFound();

            return View(instructor);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = _db.Departments.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Instructor instructor)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = _db.Departments.ToList();
                return View(instructor);
            }

            _db.Add(instructor);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var instructor = await _db.Instructors.FindAsync(id);
            if (instructor == null) return NotFound();

            ViewBag.Departments = _db.Departments.ToList();
            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Instructor instructor)
        {
            if (id != instructor.InstructorId) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Departments = _db.Departments.ToList(); 
                return View(instructor);
            }

            try
            {
                _db.Update(instructor);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InstructorExists(instructor.InstructorId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var instructor = await _db.Instructors
                .Include(i => i.Department)
                .FirstOrDefaultAsync(i => i.InstructorId == id);

            if (instructor == null) return NotFound();

            return View(instructor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var instructor = await _db.Instructors.FindAsync(id); 
            if (instructor != null)
            {
                _db.Instructors.Remove(instructor);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool InstructorExists(int id)
        {
            return _db.Instructors.Any(e => e.InstructorId == id); 
        }
    }
}
