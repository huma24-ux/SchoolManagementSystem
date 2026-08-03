using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TeacherController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            int pageSize = 10;
            var query = _context.Teachers.Include(t => t.Subjects).AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(t => t.FullName.Contains(search) || t.Specialization.Contains(search));

            var total = await query.CountAsync();
            var teachers = await query.OrderBy(t => t.FullName)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.Search = search;
            return View(teachers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var teacher = await _context.Teachers.Include(t => t.Subjects).ThenInclude(s => s.ClassRoom)
                .FirstOrDefaultAsync(t => t.TeacherId == id);
            if (teacher == null) return NotFound();
            return View(teacher);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Teacher teacher, IFormFile? photo)
        {
            if (ModelState.IsValid)
            {
                if (photo != null) teacher.PhotoPath = await SavePhoto(photo);
                _context.Add(teacher);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Teacher added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) return NotFound();
            return View(teacher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Teacher teacher, IFormFile? photo)
        {
            if (id != teacher.TeacherId) return NotFound();
            if (ModelState.IsValid)
            {
                if (photo != null)
                    teacher.PhotoPath = await SavePhoto(photo);
                else
                {
                    var existing = await _context.Teachers.AsNoTracking().FirstOrDefaultAsync(t => t.TeacherId == id);
                    teacher.PhotoPath = existing?.PhotoPath;
                }
                _context.Update(teacher);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Teacher updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.TeacherId == id);
            if (teacher == null) return NotFound();
            return View(teacher);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Teacher deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SavePhoto(IFormFile photo)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "teachers");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await photo.CopyToAsync(stream);
            return "/images/teachers/" + fileName;
        }
    }
}
