namespace CmsPanel.Models
{
    public class ContentEntry
    {
        public int Id { get; set; }
        public int DynamicTableId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = string.Empty;

        public DynamicTable DynamicTable { get; set; } = null!;
        public ICollection<ContentFieldValue> FieldValues { get; set; } = new List<ContentFieldValue>();
    }
}
