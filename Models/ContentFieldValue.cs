namespace CmsPanel.Models
{
    public class ContentFieldValue
    {
        public int Id { get; set; }
        public int ContentEntryId { get; set; }
        public int DynamicFieldId { get; set; }
        public int? LanguageId { get; set; }
        public string? Value { get; set; }

        public ContentEntry ContentEntry { get; set; } = null!;
        public DynamicField DynamicField { get; set; } = null!;
        public Language? Language { get; set; }
    }
}
