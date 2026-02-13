using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CmsPanel.Data;
using CmsPanel.Models;
using CmsPanel.ViewModels;
using System.Security.Claims;

namespace CmsPanel.Controllers
{
    [Authorize]
    public class PageController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PageController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var pages = await _context.Pages
                .Include(p => p.PageComponents)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(pages);
        }

        public IActionResult Create()
        {
            return View(new PageViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PageViewModel model)
        {
            var page = new Page
            {
                Name = model.Name,
                Slug = model.Slug,
                IsPublished = model.IsPublished,
                CreatedBy = User.FindFirstValue(ClaimTypes.Email) ?? "system"
            };

            _context.Pages.Add(page);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Sayfa başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Edit), new { id = page.Id });
        }

        // Page Builder
        public async Task<IActionResult> Edit(int id)
        {
            var page = await _context.Pages
                .Include(p => p.PageComponents.OrderBy(pc => pc.SortOrder))
                .ThenInclude(pc => pc.ComponentDefinition)
                .ThenInclude(cd => cd.Fields.OrderBy(f => f.SortOrder))
                .Include(p => p.PageComponents)
                .ThenInclude(pc => pc.FieldValues)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (page == null) return NotFound();

            var allComponents = await _context.ComponentDefinitions
                .Include(c => c.Fields)
                .ToListAsync();

            var languages = await _context.Languages.Where(l => l.IsActive).ToListAsync();

            var model = new PageViewModel
            {
                Id = page.Id,
                Name = page.Name,
                Slug = page.Slug,
                IsPublished = page.IsPublished,
                Components = page.PageComponents.Select(pc => new PageComponentViewModel
                {
                    Id = pc.Id,
                    ComponentDefinitionId = pc.ComponentDefinitionId,
                    ComponentName = pc.ComponentDefinition.DisplayName,
                    ComponentIcon = pc.ComponentDefinition.Icon ?? "bi-puzzle",
                    SortOrder = pc.SortOrder,
                    SectionName = pc.SectionName,
                    Fields = pc.ComponentDefinition.Fields.Select(f => new ComponentFieldViewModel
                    {
                        Id = f.Id,
                        FieldName = f.FieldName,
                        DisplayName = f.DisplayName,
                        FieldType = f.FieldType,
                        IsRequired = f.IsRequired,
                        IsLocalizable = f.IsLocalizable,
                        SortOrder = f.SortOrder,
                        RelatedTableId = f.RelatedTableId
                    }).ToList(),
                    FieldValues = pc.FieldValues.Select(v => new PageComponentFieldValueViewModel
                    {
                        ComponentFieldDefinitionId = v.ComponentFieldDefinitionId,
                        LanguageId = v.LanguageId,
                        Value = v.Value
                    }).ToList()
                }).ToList(),
                AvailableComponents = allComponents.Select(c => new ComponentViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    DisplayName = c.DisplayName,
                    Description = c.Description,
                    Icon = c.Icon,
                    Fields = c.Fields.Select(f => new ComponentFieldViewModel
                    {
                        Id = f.Id,
                        FieldName = f.FieldName,
                        DisplayName = f.DisplayName,
                        FieldType = f.FieldType,
                        IsRequired = f.IsRequired,
                        IsLocalizable = f.IsLocalizable
                    }).ToList()
                }).ToList(),
                Languages = languages.Select(l => new LanguageViewModel
                {
                    Id = l.Id,
                    Code = l.Code,
                    Name = l.Name,
                    IsDefault = l.IsDefault
                }).ToList()
            };

            // Load relation data for component fields
            await LoadComponentRelationData(allComponents);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePageInfo(int id, string name, string slug, bool isPublished)
        {
            var page = await _context.Pages.FindAsync(id);
            if (page == null) return NotFound();

            page.Name = name;
            page.Slug = slug;
            page.IsPublished = isPublished;
            page.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // AJAX: Add component to page
        [HttpPost]
        public async Task<IActionResult> AddComponent(int pageId, int componentDefinitionId)
        {
            var maxSort = await _context.PageComponents
                .Where(pc => pc.PageId == pageId)
                .MaxAsync(pc => (int?)pc.SortOrder) ?? 0;

            var pc = new PageComponent
            {
                PageId = pageId,
                ComponentDefinitionId = componentDefinitionId,
                SortOrder = maxSort + 1
            };

            _context.PageComponents.Add(pc);
            await _context.SaveChangesAsync();

            var component = await _context.ComponentDefinitions
                .Include(c => c.Fields.OrderBy(f => f.SortOrder))
                .FirstOrDefaultAsync(c => c.Id == componentDefinitionId);

            return Json(new
            {
                success = true,
                pageComponentId = pc.Id,
                componentName = component?.DisplayName,
                componentIcon = component?.Icon ?? "bi-puzzle",
                fields = component?.Fields.Select(f => new
                {
                    id = f.Id,
                    fieldName = f.FieldName,
                    displayName = f.DisplayName,
                    fieldType = f.FieldType.ToString(),
                    isRequired = f.IsRequired,
                    isLocalizable = f.IsLocalizable
                })
            });
        }

        // AJAX: Remove component from page
        [HttpPost]
        public async Task<IActionResult> RemoveComponent(int pageComponentId)
        {
            var pc = await _context.PageComponents
                .Include(p => p.FieldValues)
                .FirstOrDefaultAsync(p => p.Id == pageComponentId);
            if (pc == null) return Json(new { success = false });

            _context.PageComponentFieldValues.RemoveRange(pc.FieldValues);
            _context.PageComponents.Remove(pc);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // AJAX: Reorder components
        [HttpPost]
        public async Task<IActionResult> ReorderComponents([FromBody] List<ReorderItem> items)
        {
            foreach (var item in items)
            {
                var pc = await _context.PageComponents.FindAsync(item.Id);
                if (pc != null)
                {
                    pc.SortOrder = item.SortOrder;
                }
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // AJAX: Save component content
        [HttpPost]
        public async Task<IActionResult> SaveComponentContent(int pageComponentId, IFormCollection form)
        {
            var pc = await _context.PageComponents
                .Include(p => p.FieldValues)
                .Include(p => p.ComponentDefinition)
                .ThenInclude(c => c.Fields)
                .FirstOrDefaultAsync(p => p.Id == pageComponentId);
            if (pc == null) return Json(new { success = false });

            // Remove old values
            _context.PageComponentFieldValues.RemoveRange(pc.FieldValues);

            var languages = await _context.Languages.Where(l => l.IsActive).ToListAsync();

            foreach (var field in pc.ComponentDefinition.Fields)
            {
                if (field.IsLocalizable)
                {
                    foreach (var lang in languages)
                    {
                        var key = $"pc_{pageComponentId}_field_{field.Id}_lang_{lang.Id}";
                        var value = await GetComponentFieldValue(key, field, form);
                        _context.PageComponentFieldValues.Add(new PageComponentFieldValue
                        {
                            PageComponentId = pageComponentId,
                            ComponentFieldDefinitionId = field.Id,
                            LanguageId = lang.Id,
                            Value = value
                        });
                    }
                }
                else
                {
                    var key = $"pc_{pageComponentId}_field_{field.Id}";
                    var value = await GetComponentFieldValue(key, field, form);
                    _context.PageComponentFieldValues.Add(new PageComponentFieldValue
                    {
                        PageComponentId = pageComponentId,
                        ComponentFieldDefinitionId = field.Id,
                        LanguageId = null,
                        Value = value
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var page = await _context.Pages.FindAsync(id);
            if (page == null) return NotFound();

            _context.Pages.Remove(page);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Sayfa başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<string?> GetComponentFieldValue(string key, ComponentFieldDefinition field, IFormCollection form)
        {
            if (field.FieldType == Models.Enums.FieldType.Image)
            {
                var file = form.Files[key];
                if (file != null && file.Length > 0)
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsDir);
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(uploadsDir, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);
                    return $"/uploads/{fileName}";
                }
                var existingKey = $"{key}_existing";
                return form.ContainsKey(existingKey) ? form[existingKey].ToString() : null;
            }
            else if (field.FieldType == Models.Enums.FieldType.OneToMany)
            {
                var values = form[key];
                return values.Count > 0 ? string.Join(",", values) : null;
            }

            return form.ContainsKey(key) ? form[key].ToString() : null;
        }

        private async Task LoadComponentRelationData(List<ComponentDefinition> components)
        {
            var relationData = new Dictionary<int, List<(int Id, string Display)>>();
            var defaultLang = await _context.Languages.FirstOrDefaultAsync(l => l.IsDefault);

            foreach (var comp in components)
            {
                foreach (var field in comp.Fields.Where(f =>
                    f.FieldType == Models.Enums.FieldType.OneToOne ||
                    f.FieldType == Models.Enums.FieldType.OneToMany))
                {
                    if (field.RelatedTableId.HasValue && !relationData.ContainsKey(field.Id))
                    {
                        var entries = await _context.ContentEntries
                            .Where(e => e.DynamicTableId == field.RelatedTableId.Value)
                            .Include(e => e.FieldValues)
                            .ThenInclude(v => v.DynamicField)
                            .ToListAsync();

                        relationData[field.Id] = entries.Select(e =>
                        {
                            var txt = e.FieldValues
                                .Where(v => v.DynamicField.FieldType == Models.Enums.FieldType.Text)
                                .Where(v => v.LanguageId == null || v.LanguageId == defaultLang?.Id)
                                .FirstOrDefault();
                            return (e.Id, Display: txt?.Value ?? $"Kayıt #{e.Id}");
                        }).ToList();
                    }
                }
            }

            ViewBag.RelationData = relationData;
        }
    }

    public class ReorderItem
    {
        public int Id { get; set; }
        public int SortOrder { get; set; }
    }
}
