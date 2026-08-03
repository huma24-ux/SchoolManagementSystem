using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AttendanceController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(int? classId, DateTime? date)
        {
            date ??= DateTime.Today;
            ViewBag.Classes = new SelectList(_context.ClassRooms, "ClassId", "ClassName", classId);
            ViewBag.SelectedDate = date.Value.ToString("yyyy-MM-dd");
            ViewBag.SelectedClass = classId;

            List<Student> students = new();
            if (classId.HasValue)
            {
                students = await _context.Students.Where(s => s.ClassId == classId).OrderBy(s => s.FullName).ToListAsync();
                var existing = await _context.Attendances
                    .Where(a => a.ClassId == classId && a.Date.Date == date.Value.Date)
                    .ToDictionaryAsync(a => a.StudentId, a => a.Status);
                ViewBag.ExistingAttendance = existing;
            }
            return View(students);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Mark(int classId, DateTime date, List<int> studentIds, List<string> statuses)
        {
            for (int i = 0; i < studentIds.Count; i++)
            {
                var existing = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.StudentId == studentIds[i] && a.ClassId == classId && a.Date.Date == date.Date);

                var status = Enum.Parse<AttendanceStatus>(statuses[i]);

                if (existing != null)
                    existing.Status = status;
                else
                    _context.Attendances.Add(new Attendance
                    {
                        StudentId = studentIds[i],
                        ClassId = classId,
                        Date = date,
                        Status = status
                    });
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "Attendance marked successfully!";
            return RedirectToAction(nameof(Index), new { classId, date = date.ToString("yyyy-MM-dd") });
        }

        public async Task<IActionResult> StudentHistory(int studentId)
        {
            var records = await _context.Attendances.Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.Date).ToListAsync();
            ViewBag.Student = await _context.Students.FindAsync(studentId);
            return View(records);
        }
    }
}
