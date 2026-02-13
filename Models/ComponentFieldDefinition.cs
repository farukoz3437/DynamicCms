using CmsPanel.Models.Enums;

namespace CmsPanel.Models
{
    public class ComponentFieldDefinition
    {
        public int Id { get; set; }
        public int ComponentDefinitionId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public FieldType FieldType { get; set; }
        public bool IsRequired { get; set; }
        public bool IsLocalizable { get; set; }
        public int SortOrder { get; set; }

        // For relation types
        public int? RelatedTableId { get; set; }

        public ComponentDefinition ComponentDefinition { get; set; } = null!;
        public DynamicTable? RelatedTable { get; set; }
        public ICollection<PageComponentFieldValue> FieldValues { get; set; } = new List<PageComponentFieldValue>();
    }
}
