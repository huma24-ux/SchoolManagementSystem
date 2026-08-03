using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Controllers
{
    [Authorize]
    public class ResultController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ResultController(ApplicationDbContext context) => _context = context;

        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Index(int? examId)
        {
            ViewBag.Exams = new SelectList(_context.Exams.Include(e => e.Subject), "ExamId", "ExamName", examId);
            var results = new List<Result>();
            if (examId.HasValue)
                results = await _context.Results.Include(r => r.Student).Include(r => r.Exam)
                    .Where(r => r.ExamId == examId).OrderByDescending(r => r.MarksObtained).ToListAsync();
            ViewBag.SelectedExam = examId;
            return View(results);
        }

        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Create(int examId)
        {
            var exam = await _context.Exams.Include(e => e.ClassRoom).FirstOrDefaultAsync(e => e.ExamId == examId);
            if (exam == null) return NotFound();
            var students = await _context.Students.Where(s => s.ClassId == exam.ClassId).OrderBy(s => s.FullName).ToListAsync();
            ViewBag.Exam = exam;
            var existing = await _context.Results.Where(r => r.ExamId == examId).ToDictionaryAsync(r => r.StudentId, r => r.MarksObtained);
            ViewBag.Existing = existing;
            return View(students);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Create(int examId, List<int> studentIds, List<int> marks)
        {
            var exam = await _context.Exams.FindAsync(examId);
            if (exam == null) return NotFound();

            for (int i = 0; i < studentIds.Count; i++)
            {
                var grade = CalculateGrade(marks[i], exam.TotalMarks);
                var existing = await _context.Results.FirstOrDefaultAsync(r => r.StudentId == studentIds[i] && r.ExamId == examId);
                if (existing != null)
                {
                    existing.MarksObtained = marks[i];
                    existing.Grade = grade;
                }
                else
                {
                    _context.Results.Add(new Result
                    {
                        StudentId = studentIds[i],
                        ExamId = examId,
                        MarksObtained = marks[i],
                        Grade = grade,
                        Remarks = marks[i] >= exam.PassingMarks ? "Pass" : "Fail"
                    });
                }
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "Results saved successfully!";
            return RedirectToAction(nameof(Index), new { examId });
        }

        public async Task<IActionResult> StudentReport(int studentId)
        {
            var results = await _context.Results.Include(r => r.Exam).ThenInclude(e => e!.Subject)
                .Where(r => r.StudentId == studentId).ToListAsync();
            ViewBag.Student = await _context.Students.Include(s => s.ClassRoom).FirstOrDefaultAsync(s => s.StudentId == studentId);
            return View(results);
        }

        private string CalculateGrade(int marks, int total)
        {
            var pct = (double)marks / total * 100;
            return pct switch
            {
                >= 90 => "A+",
                >= 80 => "A",
                >= 70 => "B",
                >= 60 => "C",
                >= 50 => "D",
                >= 40 => "E",
                _ => "F"
            };
        }
    }
}
