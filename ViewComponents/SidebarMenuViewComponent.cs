using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CmsPanel.Data;
using CmsPanel.ViewModels;
using System.Security.Claims;

namespace CmsPanel.ViewComponents
{
    public class SidebarMenuViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public SidebarMenuViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = HttpContext.User;
            var userRoles = user.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            var isAdmin = userRoles.Contains("Admin");

            var allMenuItems = await _context.MenuItems
                .Include(m => m.MenuItemRoles)
                .ThenInclude(mr => mr.Role)
                .Include(m => m.Children.OrderBy(c => c.SortOrder))
                .ThenInclude(c => c.MenuItemRoles)
                .Include(m => m.Page)
                .Include(m => m.DynamicTable)
                .Where(m => m.ParentId == null)
                .OrderBy(m => m.SortOrder)
                .ToListAsync();

            // Filter by role
            var visibleItems = allMenuItems.Where(m =>
                isAdmin ||
                !m.MenuItemRoles.Any() ||
                m.MenuItemRoles.Any(mr => userRoles.Contains(mr.Role.Name!) && mr.CanView)
            ).Select(m => new MenuItemViewModel
            {
                Id = m.Id,
                Title = m.Title,
                Url = GetMenuUrl(m),
                Icon = m.Icon ?? "bi-file-text",
                Children = m.Children.Where(c =>
                    isAdmin ||
                    !c.MenuItemRoles.Any() ||
                    c.MenuItemRoles.Any(mr => userRoles.Contains(mr.Role.Name!) && mr.CanView)
                ).Select(c => new MenuItemViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    Url = GetMenuUrl(c),
                    Icon = c.Icon ?? "bi-file-text"
                }).ToList()
            }).ToList();

            return View(visibleItems);
        }

        private string GetMenuUrl(Models.MenuItem m)
        {
            if (!string.IsNullOrEmpty(m.Url)) return m.Url;
            if (m.PageId.HasValue) return $"/Page/Edit/{m.PageId}";
            if (m.DynamicTableId.HasValue) return $"/Content/Index?tableId={m.DynamicTableId}";
            return "#";
        }
    }
}
