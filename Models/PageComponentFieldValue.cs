namespace CmsPanel.Models
{
    public class PageComponentFieldValue
    {
        public int Id { get; set; }
        public int PageComponentId { get; set; }
        public int ComponentFieldDefinitionId { get; set; }
        public int? LanguageId { get; set; }
        public string? Value { get; set; }

        public PageComponent PageComponent { get; set; } = null!;
        public ComponentFieldDefinition ComponentFieldDefinition { get; set; } = null!;
        public Language? Language { get; set; }
    }
}
