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
    public class ContentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ContentController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index(int tableId)
        {
            var table = await _context.DynamicTables
                .Include(t => t.Fields)
                .FirstOrDefaultAsync(t => t.Id == tableId);
            if (table == null) return NotFound();

            var entries = await _context.ContentEntries
                .Where(e => e.DynamicTableId == tableId)
                .Include(e => e.FieldValues)
                .ThenInclude(v => v.DynamicField)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            ViewBag.Table = table;
            ViewBag.DefaultLanguage = await _context.Languages.FirstOrDefaultAsync(l => l.IsDefault);
            return View(entries);
        }

        public async Task<IActionResult> Create(int tableId)
        {
            var table = await _context.DynamicTables
                .Include(t => t.Fields.OrderBy(f => f.SortOrder))
                .ThenInclude(f => f.RelatedTable)
                .FirstOrDefaultAsync(t => t.Id == tableId);
            if (table == null) return NotFound();

            var languages = await _context.Languages.Where(l => l.IsActive).ToListAsync();

            var model = new ContentEntryViewModel
            {
                DynamicTableId = tableId,
                TableDisplayName = table.DisplayName,
                Fields = table.Fields.Select(f => new DynamicFieldViewModel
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
                }).ToList(),
                Languages = languages.Select(l => new LanguageViewModel
                {
                    Id = l.Id,
                    Code = l.Code,
                    Name = l.Name,
                    IsDefault = l.IsDefault
                }).ToList()
            };

            await LoadRelationData(table);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int tableId, IFormCollection form)
        {
            var table = await _context.DynamicTables
                .Include(t => t.Fields)
                .FirstOrDefaultAsync(t => t.Id == tableId);
            if (table == null) return NotFound();

            var entry = new ContentEntry
            {
                DynamicTableId = tableId,
                CreatedBy = User.FindFirstValue(ClaimTypes.Email) ?? "system"
            };
            _context.ContentEntries.Add(entry);
            await _context.SaveChangesAsync();

            var languages = await _context.Languages.Where(l => l.IsActive).ToListAsync();

            foreach (var field in table.Fields)
            {
                if (field.IsLocalizable)
                {
                    foreach (var lang in languages)
                    {
                        var key = $"field_{field.Id}_lang_{lang.Id}";
                        var value = await GetFieldValue(key, field, form);
                        _context.ContentFieldValues.Add(new ContentFieldValue
                        {
                            ContentEntryId = entry.Id,
                            DynamicFieldId = field.Id,
                            LanguageId = lang.Id,
                            Value = value
                        });
                    }
                }
                else
                {
                    var key = $"field_{field.Id}";
                    var value = await GetFieldValue(key, field, form);
                    _context.ContentFieldValues.Add(new ContentFieldValue
                    {
                        ContentEntryId = entry.Id,
                        DynamicFieldId = field.Id,
                        LanguageId = null,
                        Value = value
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "İçerik başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index), new { tableId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entry = await _context.ContentEntries
                .Include(e => e.DynamicTable)
                .ThenInclude(t => t.Fields.OrderBy(f => f.SortOrder))
                .ThenInclude(f => f.RelatedTable)
                .Include(e => e.FieldValues)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (entry == null) return NotFound();

            var languages = await _context.Languages.Where(l => l.IsActive).ToListAsync();

            var model = new ContentEntryViewModel
            {
                Id = entry.Id,
                DynamicTableId = entry.DynamicTableId,
                TableDisplayName = entry.DynamicTable.DisplayName,
                Fields = entry.DynamicTable.Fields.Select(f => new DynamicFieldViewModel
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
                }).ToList(),
                FieldValues = entry.FieldValues.Select(v => new ContentFieldValueViewModel
                {
                    DynamicFieldId = v.DynamicFieldId,
                    LanguageId = v.LanguageId,
                    Value = v.Value
                }).ToList(),
                Languages = languages.Select(l => new LanguageViewModel
                {
                    Id = l.Id,
                    Code = l.Code,
                    Name = l.Name,
                    IsDefault = l.IsDefault
                }).ToList()
            };

            await LoadRelationData(entry.DynamicTable);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection form)
        {
            var entry = await _context.ContentEntries
                .Include(e => e.DynamicTable)
                .ThenInclude(t => t.Fields)
                .Include(e => e.FieldValues)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (entry == null) return NotFound();

            entry.UpdatedAt = DateTime.UtcNow;

            // Remove old values
            _context.ContentFieldValues.RemoveRange(entry.FieldValues);

            var languages = await _context.Languages.Where(l => l.IsActive).ToListAsync();

            foreach (var field in entry.DynamicTable.Fields)
            {
                if (field.IsLocalizable)
                {
                    foreach (var lang in languages)
                    {
                        var key = $"field_{field.Id}_lang_{lang.Id}";
                        var value = await GetFieldValue(key, field, form);
                        _context.ContentFieldValues.Add(new ContentFieldValue
                        {
                            ContentEntryId = entry.Id,
                            DynamicFieldId = field.Id,
                            LanguageId = lang.Id,
                            Value = value
                        });
                    }
                }
                else
                {
                    var key = $"field_{field.Id}";
                    var value = await GetFieldValue(key, field, form);
                    _context.ContentFieldValues.Add(new ContentFieldValue
                    {
                        ContentEntryId = entry.Id,
                        DynamicFieldId = field.Id,
                        LanguageId = null,
                        Value = value
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "İçerik başarıyla güncellendi.";
            return RedirectToAction(nameof(Index), new { tableId = entry.DynamicTableId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entry = await _context.ContentEntries.FindAsync(id);
            if (entry == null) return NotFound();

            var tableId = entry.DynamicTableId;
            _context.ContentEntries.Remove(entry);
            await _context.SaveChangesAsync();
            TempData["Success"] = "İçerik başarıyla silindi.";
            return RedirectToAction(nameof(Index), new { tableId });
        }

        private async Task<string?> GetFieldValue(string key, DynamicField field, IFormCollection form)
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
                // Keep existing value if no new file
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

        private async Task LoadRelationData(DynamicTable table)
        {
            var relationFields = table.Fields.Where(f =>
                f.FieldType == Models.Enums.FieldType.OneToOne ||
                f.FieldType == Models.Enums.FieldType.OneToMany).ToList();

            var relationData = new Dictionary<int, List<(int Id, string Display)>>();

            foreach (var field in relationFields)
            {
                if (field.RelatedTableId.HasValue)
                {
                    var relatedEntries = await _context.ContentEntries
                        .Where(e => e.DynamicTableId == field.RelatedTableId.Value)
                        .Include(e => e.FieldValues)
                        .ThenInclude(v => v.DynamicField)
                        .ToListAsync();

                    var defaultLang = await _context.Languages.FirstOrDefaultAsync(l => l.IsDefault);

                    var items = relatedEntries.Select(e =>
                    {
                        var firstTextField = e.FieldValues
                            .Where(v => v.DynamicField.FieldType == Models.Enums.FieldType.Text)
                            .Where(v => v.LanguageId == null || v.LanguageId == defaultLang?.Id)
                            .FirstOrDefault();
                        return (e.Id, Display: firstTextField?.Value ?? $"Kayıt #{e.Id}");
                    }).ToList();

                    relationData[field.Id] = items;
                }
            }

            ViewBag.RelationData = relationData;
        }

        // API: Get relation entries
        [HttpGet]
        public async Task<IActionResult> GetRelationEntries(int tableId)
        {
            var entries = await _context.ContentEntries
                .Where(e => e.DynamicTableId == tableId)
                .Include(e => e.FieldValues)
                .ThenInclude(v => v.DynamicField)
                .ToListAsync();

            var defaultLang = await _context.Languages.FirstOrDefaultAsync(l => l.IsDefault);

            var result = entries.Select(e =>
            {
                var firstText = e.FieldValues
                    .Where(v => v.DynamicField.FieldType == Models.Enums.FieldType.Text)
                    .Where(v => v.LanguageId == null || v.LanguageId == defaultLang?.Id)
                    .FirstOrDefault();
                return new { id = e.Id, display = firstText?.Value ?? $"Kayıt #{e.Id}" };
            });

            return Json(result);
        }
    }
}
