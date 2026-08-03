using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public FeeController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(FeeStatus? status, int page = 1)
        {
            int pageSize = 10;
            var query = _context.Fees.Include(f => f.Student).AsQueryable();
            if (status.HasValue) query = query.Where(f => f.Status == status);

            var total = await query.CountAsync();
            var fees = await query.OrderByDescending(f => f.DueDate)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.Status = status;
            return View(fees);
        }

        public IActionResult Create()
        {
            ViewBag.Students = new SelectList(_context.Students, "StudentId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fee fee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fee);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Fee record created!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Students = new SelectList(_context.Students, "StudentId", "FullName", fee.StudentId);
            return View(fee);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var fee = await _context.Fees.FindAsync(id);
            if (fee == null) return NotFound();
            ViewBag.Students = new SelectList(_context.Students, "StudentId", "FullName", fee.StudentId);
            return View(fee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Fee fee)
        {
            if (id != fee.FeeId) return NotFound();
            if (ModelState.IsValid)
            {
                if (fee.AmountPaid >= fee.AmountDue) { fee.Status = FeeStatus.Paid; fee.PaidDate = DateTime.Now; }
                else if (fee.AmountPaid > 0) fee.Status = FeeStatus.Partial;
                else fee.Status = FeeStatus.Unpaid;

                _context.Update(fee);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Fee record updated!";
                return RedirectToAction(nameof(Index));
            }
            return View(fee);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var fee = await _context.Fees.Include(f => f.Student).FirstOrDefaultAsync(f => f.FeeId == id);
            if (fee == null) return NotFound();
            return View(fee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fee = await _context.Fees.FindAsync(id);
            if (fee != null)
            {
                _context.Fees.Remove(fee);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Fee record deleted!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
