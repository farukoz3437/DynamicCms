namespace CmsPanel.Models
{
    public class PageComponent
    {
        public int Id { get; set; }
        public int PageId { get; set; }
        public int ComponentDefinitionId { get; set; }
        public int SortOrder { get; set; }
        public string? SectionName { get; set; }

        public Page Page { get; set; } = null!;
        public ComponentDefinition ComponentDefinition { get; set; } = null!;
        public ICollection<PageComponentFieldValue> FieldValues { get; set; } = new List<PageComponentFieldValue>();
    }
}
