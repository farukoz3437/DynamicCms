using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CmsPanel.Data;
using CmsPanel.Models;
using CmsPanel.ViewModels;

namespace CmsPanel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LanguageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LanguageController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var languages = await _context.Languages.OrderByDescending(l => l.IsDefault).ThenBy(l => l.Name).ToListAsync();
            return View(languages);
        }

        public IActionResult Create() => View(new LanguageViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LanguageViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError("", "Dil kodu ve adı zorunludur.");
                return View(model);
            }

            var lang = new Language
            {
                Code = model.Code.Trim().ToLower(),
                Name = model.Name.Trim(),
                IsDefault = model.IsDefault,
                IsActive = true
            };

            if (model.IsDefault)
            {
                var existing = await _context.Languages.Where(l => l.IsDefault).ToListAsync();
                foreach (var l in existing) l.IsDefault = false;
            }

            _context.Languages.Add(lang);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Dil başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var lang = await _context.Languages.FindAsync(id);
            if (lang == null) return NotFound();
            lang.IsActive = !lang.IsActive;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefault(int id)
        {
            var allLangs = await _context.Languages.ToListAsync();
            foreach (var l in allLangs) l.IsDefault = l.Id == id;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Varsayılan dil güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lang = await _context.Languages.FindAsync(id);
            if (lang == null) return NotFound();
            if (lang.IsDefault)
            {
                TempData["Error"] = "Varsayılan dil silinemez.";
                return RedirectToAction(nameof(Index));
            }
            _context.Languages.Remove(lang);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Dil başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
