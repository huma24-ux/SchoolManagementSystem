using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public StudentController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index(string? search, int? classId, int page = 1)
        {
            int pageSize = 10;
            var query = _context.Students.Include(s => s.ClassRoom).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.FullName.Contains(search) || s.RollNumber.Contains(search));

            if (classId.HasValue)
                query = query.Where(s => s.ClassId == classId);

            var total = await query.CountAsync();
            var students = await query.OrderBy(s => s.FullName)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName", classId);
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.Search = search;
            return View(students);
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _context.Students.Include(s => s.ClassRoom)
                .Include(s => s.Results).ThenInclude(r => r.Exam)
                .Include(s => s.Fees)
                .FirstOrDefaultAsync(s => s.StudentId == id);
            if (student == null) return NotFound();
            return View(student);
        }

        public IActionResult Create()
        {
            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student, IFormFile? photo)
        {
            if (ModelState.IsValid)
            {
                if (photo != null)
                    student.PhotoPath = await SavePhoto(photo);

                if (string.IsNullOrEmpty(student.RollNumber))
                    student.RollNumber = "STU" + DateTime.Now.Ticks.ToString().Substring(10);

                _context.Add(student);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Student added successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName", student.ClassId);
            return View(student);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName", student.ClassId);
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student, IFormFile? photo)
        {
            if (id != student.StudentId) return NotFound();
            if (ModelState.IsValid)
            {
                if (photo != null)
                    student.PhotoPath = await SavePhoto(photo);
                else
                {
                    var existing = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentId == id);
                    student.PhotoPath = existing?.PhotoPath;
                }
                _context.Update(student);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Student updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName", student.ClassId);
            return View(student);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.Include(s => s.ClassRoom).FirstOrDefaultAsync(s => s.StudentId == id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Student deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SavePhoto(IFormFile photo)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "students");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await photo.CopyToAsync(stream);
            return "/images/students/" + fileName;
        }
    }
}
