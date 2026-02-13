using CmsPanel.Models.Enums;

namespace CmsPanel.Models
{
    public class DynamicField
    {
        public int Id { get; set; }
        public int DynamicTableId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public FieldType FieldType { get; set; }
        public bool IsRequired { get; set; }
        public bool IsLocalizable { get; set; }
        public int SortOrder { get; set; }

        // For relation types (OneToOne, OneToMany)
        public int? RelatedTableId { get; set; }

        public DynamicTable DynamicTable { get; set; } = null!;
        public DynamicTable? RelatedTable { get; set; }
        public ICollection<ContentFieldValue> FieldValues { get; set; } = new List<ContentFieldValue>();
    }
}
