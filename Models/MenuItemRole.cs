using Microsoft.AspNetCore.Identity;

namespace CmsPanel.Models
{
    public class MenuItemRole
    {
        public int Id { get; set; }
        public int MenuItemId { get; set; }
        public string RoleId { get; set; } = string.Empty;
        public bool CanView { get; set; } = true;
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        public MenuItem MenuItem { get; set; } = null!;
        public IdentityRole Role { get; set; } = null!;
    }
}
