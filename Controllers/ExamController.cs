using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class ExamController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ExamController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var exams = await _context.Exams.Include(e => e.ClassRoom).Include(e => e.Subject)
                .OrderByDescending(e => e.ExamDate).ToListAsync();
            return View(exams);
        }

        public IActionResult Create()
        {
            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName");
            ViewBag.Subjects = new SelectList(_context.Subjects, "SubjectId", "SubjectName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exam exam)
        {
            if (ModelState.IsValid)
            {
                _context.Add(exam);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Exam scheduled successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName", exam.ClassId);
            ViewBag.Subjects = new SelectList(_context.Subjects, "SubjectId", "SubjectName", exam.SubjectId);
            return View(exam);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null) return NotFound();
            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName", exam.ClassId);
            ViewBag.Subjects = new SelectList(_context.Subjects, "SubjectId", "SubjectName", exam.SubjectId);
            return View(exam);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Exam exam)
        {
            if (id != exam.ExamId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(exam);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Exam updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(exam);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var exam = await _context.Exams.Include(e => e.ClassRoom).Include(e => e.Subject)
                .FirstOrDefaultAsync(e => e.ExamId == id);
            if (exam == null) return NotFound();
            return View(exam);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam != null)
            {
                _context.Exams.Remove(exam);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Exam deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
