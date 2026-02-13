using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CmsPanel.Data;
using CmsPanel.Models;
using CmsPanel.Models.Enums;
using CmsPanel.ViewModels;

namespace CmsPanel.Controllers
{
    [Authorize]
    public class DynamicTableController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DynamicTableController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tables = await _context.DynamicTables
                .Include(t => t.Fields)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            return View(tables);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.AllTables = await _context.DynamicTables.ToListAsync();
            return View(new DynamicTableViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DynamicTableViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AllTables = await _context.DynamicTables.ToListAsync();
                return View(model);
            }

            var table = new DynamicTable
            {
                Name = model.Name,
                DisplayName = model.DisplayName,
                Description = model.Description
            };

            _context.DynamicTables.Add(table);
            await _context.SaveChangesAsync();

            // Add fields
            if (model.Fields != null)
            {
                foreach (var f in model.Fields)
                {
                    var field = new DynamicField
                    {
                        DynamicTableId = table.Id,
                        FieldName = f.FieldName,
                        DisplayName = f.DisplayName,
                        FieldType = f.FieldType,
                        IsRequired = f.IsRequired,
                        IsLocalizable = f.IsLocalizable,
                        SortOrder = f.SortOrder,
                        RelatedTableId = f.RelatedTableId
                    };
                    _context.DynamicFields.Add(field);
                }
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Tablo başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var table = await _context.DynamicTables
                .Include(t => t.Fields)
                .ThenInclude(f => f.RelatedTable)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (table == null) return NotFound();

            var model = new DynamicTableViewModel
            {
                Id = table.Id,
                Name = table.Name,
                DisplayName = table.DisplayName,
                Description = table.Description,
                Fields = table.Fields.OrderBy(f => f.SortOrder).Select(f => new DynamicFieldViewModel
                {
                    Id = f.Id,
                    FieldName = f.FieldName,
                    DisplayName = f.DisplayName,
                    FieldType = f.FieldType,
                    IsRequired = f.IsRequired,
                    IsLocalizable = f.IsLocalizable,
                    SortOrder = f.SortOrder,
                    RelatedTableId = f.RelatedTableId,
                    RelatedTableName = f.RelatedTable?.DisplayName
                }).ToList()
            };

            ViewBag.AllTables = await _context.DynamicTables.Where(t => t.Id != id).ToListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DynamicTableViewModel model)
        {
            var table = await _context.DynamicTables
                .Include(t => t.Fields)
                .FirstOrDefaultAsync(t => t.Id == model.Id);

            if (table == null) return NotFound();

            table.Name = model.Name;
            table.DisplayName = model.DisplayName;
            table.Description = model.Description;

            // Remove old fields and add new ones
            _context.DynamicFields.RemoveRange(table.Fields);

            if (model.Fields != null)
            {
                foreach (var f in model.Fields)
                {
                    var field = new DynamicField
                    {
                        DynamicTableId = table.Id,
                        FieldName = f.FieldName,
                        DisplayName = f.DisplayName,
                        FieldType = f.FieldType,
                        IsRequired = f.IsRequired,
                        IsLocalizable = f.IsLocalizable,
                        SortOrder = f.SortOrder,
                        RelatedTableId = f.RelatedTableId
                    };
                    _context.DynamicFields.Add(field);
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Tablo başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var table = await _context.DynamicTables.FindAsync(id);
            if (table == null) return NotFound();

            _context.DynamicTables.Remove(table);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Tablo başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
