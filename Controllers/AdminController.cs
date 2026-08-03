using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.ViewModels;

namespace SchoolManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Dashboard()
        {
            var today = DateTime.Today;
            var vm = new DashboardViewModel
            {
                TotalStudents = await _context.Students.CountAsync(),
                TotalTeachers = await _context.Teachers.CountAsync(),
                TotalClasses = await _context.ClassRooms.CountAsync(),
                TotalSubjects = await _context.Subjects.CountAsync(),
                TotalFeesCollected = await _context.Fees.SumAsync(f => (decimal?)f.AmountPaid) ?? 0,
                TotalFeesPending = await _context.Fees.Where(f => f.Status != FeeStatus.Paid)
                    .SumAsync(f => (decimal?)(f.AmountDue - f.AmountPaid)) ?? 0,
                PresentToday = await _context.Attendances.CountAsync(a => a.Date.Date == today && a.Status == AttendanceStatus.Present),
                AbsentToday = await _context.Attendances.CountAsync(a => a.Date.Date == today && a.Status == AttendanceStatus.Absent),
                UpcomingExams = await _context.Exams.Include(e => e.Subject).Include(e => e.ClassRoom)
                    .Where(e => e.ExamDate >= today).OrderBy(e => e.ExamDate).Take(5)
                    .Select(e => new UpcomingExamVM
                    {
                        ExamName = e.ExamName,
                        SubjectName = e.Subject!.SubjectName,
                        ClassName = e.ClassRoom!.ClassName + " - " + e.ClassRoom.Section,
                        ExamDate = e.ExamDate
                    }).ToListAsync()
            };
            return View(vm);
        }

        public async Task<IActionResult> Reports()
        {
            ViewBag.ClassWiseStudents = await _context.ClassRooms
                .Select(c => new { c.ClassName, c.Section, Count = c.Students.Count })
                .ToListAsync();

            ViewBag.FeeCollection = await _context.Fees.GroupBy(f => f.Status)
                .Select(g => new { Status = g.Key.ToString(), Total = g.Sum(f => f.AmountPaid) })
                .ToListAsync();

            return View();
        }

        // Class & Subject management
        public async Task<IActionResult> Classes() => View(await _context.ClassRooms.Include(c => c.Students).ToListAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddClass(ClassRoom classRoom)
        {
            _context.Add(classRoom);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Class added!";
            return RedirectToAction(nameof(Classes));
        }

        public async Task<IActionResult> Subjects() => View(await _context.Subjects.Include(s => s.ClassRoom).Include(s => s.Teacher).ToListAsync());

        [HttpGet]
        public IActionResult AddSubject()
        {
            ViewBag.Classes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.ClassRooms, "ClassId", "ClassName");
            ViewBag.Teachers = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Teachers, "TeacherId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSubject(Subject subject)
        {
            _context.Add(subject);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Subject added!";
            return RedirectToAction(nameof(Subjects));
        }
    }
}
