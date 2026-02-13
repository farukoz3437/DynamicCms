namespace CmsPanel.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Url { get; set; }
        public string? Icon { get; set; }
        public int? PageId { get; set; }
        public int? DynamicTableId { get; set; }
        public int? ParentId { get; set; }
        public int SortOrder { get; set; }

        public Page? Page { get; set; }
        public DynamicTable? DynamicTable { get; set; }
        public MenuItem? Parent { get; set; }
        public ICollection<MenuItem> Children { get; set; } = new List<MenuItem>();
        public ICollection<MenuItemRole> MenuItemRoles { get; set; } = new List<MenuItemRole>();
    }
}
