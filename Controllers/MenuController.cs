using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CmsPanel.Data;
using CmsPanel.Models;
using CmsPanel.ViewModels;

namespace CmsPanel.Controllers
{
    [Authorize]
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;

        public MenuController(ApplicationDbContext context, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var menuItems = await _context.MenuItems
                .Include(m => m.Children.OrderBy(c => c.SortOrder))
                .Include(m => m.Page)
                .Include(m => m.DynamicTable)
                .Include(m => m.MenuItemRoles)
                .ThenInclude(mr => mr.Role)
                .Where(m => m.ParentId == null)
                .OrderBy(m => m.SortOrder)
                .ToListAsync();
            return View(menuItems);
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagData();
            return View(new MenuItemViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItemViewModel model)
        {
            var menuItem = new MenuItem
            {
                Title = model.Title,
                Url = model.Url,
                Icon = model.Icon ?? "bi-file-text",
                PageId = model.PageId,
                DynamicTableId = model.DynamicTableId,
                ParentId = model.ParentId,
                SortOrder = model.SortOrder
            };

            _context.MenuItems.Add(menuItem);
            await _context.SaveChangesAsync();

            // Save role permissions
            if (model.RolePermissions != null)
            {
                foreach (var rp in model.RolePermissions.Where(r => r.CanView || r.CanCreate || r.CanEdit || r.CanDelete))
                {
                    _context.MenuItemRoles.Add(new MenuItemRole
                    {
                        MenuItemId = menuItem.Id,
                        RoleId = rp.RoleId,
                        CanView = rp.CanView,
                        CanCreate = rp.CanCreate,
                        CanEdit = rp.CanEdit,
                        CanDelete = rp.CanDelete
                    });
                }
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Menü öğesi başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var menuItem = await _context.MenuItems
                .Include(m => m.MenuItemRoles)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (menuItem == null) return NotFound();

            var allRoles = await _roleManager.Roles.ToListAsync();

            var model = new MenuItemViewModel
            {
                Id = menuItem.Id,
                Title = menuItem.Title,
                Url = menuItem.Url,
                Icon = menuItem.Icon,
                PageId = menuItem.PageId,
                DynamicTableId = menuItem.DynamicTableId,
                ParentId = menuItem.ParentId,
                SortOrder = menuItem.SortOrder,
                RolePermissions = allRoles.Select(r =>
                {
                    var existing = menuItem.MenuItemRoles.FirstOrDefault(mr => mr.RoleId == r.Id);
                    return new MenuItemRoleViewModel
                    {
                        RoleId = r.Id,
                        RoleName = r.Name!,
                        CanView = existing?.CanView ?? false,
                        CanCreate = existing?.CanCreate ?? false,
                        CanEdit = existing?.CanEdit ?? false,
                        CanDelete = existing?.CanDelete ?? false
                    };
                }).ToList()
            };

            await LoadViewBagData();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MenuItemViewModel model)
        {
            var menuItem = await _context.MenuItems
                .Include(m => m.MenuItemRoles)
                .FirstOrDefaultAsync(m => m.Id == model.Id);
            if (menuItem == null) return NotFound();

            menuItem.Title = model.Title;
            menuItem.Url = model.Url;
            menuItem.Icon = model.Icon ?? "bi-file-text";
            menuItem.PageId = model.PageId;
            menuItem.DynamicTableId = model.DynamicTableId;
            menuItem.ParentId = model.ParentId;
            menuItem.SortOrder = model.SortOrder;

            // Update role permissions
            _context.MenuItemRoles.RemoveRange(menuItem.MenuItemRoles);
            if (model.RolePermissions != null)
            {
                foreach (var rp in model.RolePermissions.Where(r => r.CanView || r.CanCreate || r.CanEdit || r.CanDelete))
                {
                    _context.MenuItemRoles.Add(new MenuItemRole
                    {
                        MenuItemId = menuItem.Id,
                        RoleId = rp.RoleId,
                        CanView = rp.CanView,
                        CanCreate = rp.CanCreate,
                        CanEdit = rp.CanEdit,
                        CanDelete = rp.CanDelete
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Menü öğesi başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var menuItem = await _context.MenuItems.FindAsync(id);
            if (menuItem == null) return NotFound();

            _context.MenuItems.Remove(menuItem);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Menü öğesi başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewBagData()
        {
            ViewBag.Pages = await _context.Pages.ToListAsync();
            ViewBag.Tables = await _context.DynamicTables.ToListAsync();
            ViewBag.ParentMenuItems = await _context.MenuItems.Where(m => m.ParentId == null).ToListAsync();
            ViewBag.Roles = await _roleManager.Roles.ToListAsync();
        }
    }
}
