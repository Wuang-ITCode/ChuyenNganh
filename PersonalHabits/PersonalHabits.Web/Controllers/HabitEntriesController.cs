using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalHabits.Infrastructure.Data;
using PersonalHabits.Domain.Entities;

namespace PersonalHabits.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HabitEntriesController : Controller
    {
        private readonly AppDbContext _context;

        public HabitEntriesController(AppDbContext context)
        {
            _context = context;
        }

        // =============== INDEX – DANH SÁCH ===============
        public async Task<IActionResult> Index()
        {
            var items = await _context.HabitEntries
                .OrderByDescending(h => h.Date)
                .ThenByDescending(h => h.Id)
                .ToListAsync();

            return View(items);
        }

        // =============== DETAILS – CHI TIẾT ===============
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var habitEntry = await _context.HabitEntries
                .FirstOrDefaultAsync(h => h.Id == id);

            if (habitEntry == null) return NotFound();

            return View(habitEntry);
        }

        // =============== CREATE – GET ===============
        [HttpGet]
        public IActionResult Create()
        {
            var model = new HabitEntry
            {
                Date = DateOnly.FromDateTime(System.DateTime.Today)
            };
            return View(model);
        }

        // =============== CREATE – POST ===============
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HabitEntry habitEntry)
        {
            if (!ModelState.IsValid)
                return View(habitEntry);

            _context.HabitEntries.Add(habitEntry);
            await _context.SaveChangesAsync();

            TempData["AdminMessage"] = "✅ Đã thêm log thói quen mới.";
            return RedirectToAction(nameof(Index));
        }

        // =============== EDIT – GET ===============
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var habitEntry = await _context.HabitEntries.FindAsync(id);
            if (habitEntry == null) return NotFound();

            return View(habitEntry);
        }

        // =============== EDIT – POST ===============
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HabitEntry habitEntry)
        {
            if (id != habitEntry.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(habitEntry);

            try
            {
                _context.Update(habitEntry);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "✅ Đã cập nhật log thói quen.";
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.HabitEntries.AnyAsync(h => h.Id == id);
                if (!exists) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // =============== DELETE – GET (XÁC NHẬN) ===============
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var habitEntry = await _context.HabitEntries
                .FirstOrDefaultAsync(h => h.Id == id);

            if (habitEntry == null) return NotFound();

            return View(habitEntry);
        }

        // =============== DELETE – POST ===============
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var habitEntry = await _context.HabitEntries.FindAsync(id);
            if (habitEntry != null)
            {
                _context.HabitEntries.Remove(habitEntry);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "✅ Đã xóa log thói quen.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
