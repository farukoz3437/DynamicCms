namespace CmsPanel.Models
{
    public class ComponentDefinition
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ComponentFieldDefinition> Fields { get; set; } = new List<ComponentFieldDefinition>();
        public ICollection<PageComponent> PageComponents { get; set; } = new List<PageComponent>();
    }
}
