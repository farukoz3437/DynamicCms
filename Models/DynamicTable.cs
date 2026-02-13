namespace CmsPanel.Models
{
    public class DynamicTable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<DynamicField> Fields { get; set; } = new List<DynamicField>();
        public ICollection<ContentEntry> ContentEntries { get; set; } = new List<ContentEntry>();
    }
}
