using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CmsPanel.Data;
using CmsPanel.Models;
using CmsPanel.ViewModels;

namespace CmsPanel.Controllers
{
    [Authorize]
    public class ComponentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ComponentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var components = await _context.ComponentDefinitions
                .Include(c => c.Fields)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return View(components);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.AllTables = await _context.DynamicTables.ToListAsync();
            return View(new ComponentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ComponentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AllTables = await _context.DynamicTables.ToListAsync();
                return View(model);
            }

            var component = new ComponentDefinition
            {
                Name = model.Name,
                DisplayName = model.DisplayName,
                Description = model.Description,
                Icon = model.Icon ?? "bi-puzzle"
            };

            _context.ComponentDefinitions.Add(component);
            await _context.SaveChangesAsync();

            if (model.Fields != null)
            {
                foreach (var f in model.Fields)
                {
                    _context.ComponentFieldDefinitions.Add(new ComponentFieldDefinition
                    {
                        ComponentDefinitionId = component.Id,
                        FieldName = f.FieldName,
                        DisplayName = f.DisplayName,
                        FieldType = f.FieldType,
                        IsRequired = f.IsRequired,
                        IsLocalizable = f.IsLocalizable,
                        SortOrder = f.SortOrder,
                        RelatedTableId = f.RelatedTableId
                    });
                }
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Component başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var component = await _context.ComponentDefinitions
                .Include(c => c.Fields)
                .ThenInclude(f => f.RelatedTable)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (component == null) return NotFound();

            var model = new ComponentViewModel
            {
                Id = component.Id,
                Name = component.Name,
                DisplayName = component.DisplayName,
                Description = component.Description,
                Icon = component.Icon,
                Fields = component.Fields.OrderBy(f => f.SortOrder).Select(f => new ComponentFieldViewModel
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

            ViewBag.AllTables = await _context.DynamicTables.ToListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ComponentViewModel model)
        {
            var component = await _context.ComponentDefinitions
                .Include(c => c.Fields)
                .FirstOrDefaultAsync(c => c.Id == model.Id);
            if (component == null) return NotFound();

            component.Name = model.Name;
            component.DisplayName = model.DisplayName;
            component.Description = model.Description;
            component.Icon = model.Icon ?? "bi-puzzle";

            _context.ComponentFieldDefinitions.RemoveRange(component.Fields);

            if (model.Fields != null)
            {
                foreach (var f in model.Fields)
                {
                    _context.ComponentFieldDefinitions.Add(new ComponentFieldDefinition
                    {
                        ComponentDefinitionId = component.Id,
                        FieldName = f.FieldName,
                        DisplayName = f.DisplayName,
                        FieldType = f.FieldType,
                        IsRequired = f.IsRequired,
                        IsLocalizable = f.IsLocalizable,
                        SortOrder = f.SortOrder,
                        RelatedTableId = f.RelatedTableId
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Component başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var component = await _context.ComponentDefinitions.FindAsync(id);
            if (component == null) return NotFound();

            _context.ComponentDefinitions.Remove(component);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Component başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
