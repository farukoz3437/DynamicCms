using CmsPanel.Models.Enums;

namespace CmsPanel.ViewModels
{
    // ===== DynamicTable =====
    public class DynamicTableViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<DynamicFieldViewModel> Fields { get; set; } = new();
    }

    public class DynamicFieldViewModel
    {
        public int Id { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public FieldType FieldType { get; set; }
        public bool IsRequired { get; set; }
        public bool IsLocalizable { get; set; }
        public int SortOrder { get; set; }
        public int? RelatedTableId { get; set; }
        public string? RelatedTableName { get; set; }
    }

    // ===== Content =====
    public class ContentEntryViewModel
    {
        public int Id { get; set; }
        public int DynamicTableId { get; set; }
        public string TableDisplayName { get; set; } = string.Empty;
        public List<ContentFieldValueViewModel> FieldValues { get; set; } = new();
        public List<DynamicFieldViewModel> Fields { get; set; } = new();
        public List<LanguageViewModel> Languages { get; set; } = new();
    }

    public class ContentFieldValueViewModel
    {
        public int DynamicFieldId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public int? LanguageId { get; set; }
        public string? Value { get; set; }
    }

    // ===== Component =====
    public class ComponentViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public List<ComponentFieldViewModel> Fields { get; set; } = new();
    }

    public class ComponentFieldViewModel
    {
        public int Id { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public FieldType FieldType { get; set; }
        public bool IsRequired { get; set; }
        public bool IsLocalizable { get; set; }
        public int SortOrder { get; set; }
        public int? RelatedTableId { get; set; }
        public string? RelatedTableName { get; set; }
    }

    // ===== Page =====
    public class PageViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public List<PageComponentViewModel> Components { get; set; } = new();
        public List<ComponentViewModel> AvailableComponents { get; set; } = new();
        public List<LanguageViewModel> Languages { get; set; } = new();
    }

    public class PageComponentViewModel
    {
        public int Id { get; set; }
        public int ComponentDefinitionId { get; set; }
        public string ComponentName { get; set; } = string.Empty;
        public string ComponentIcon { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public string? SectionName { get; set; }
        public List<ComponentFieldViewModel> Fields { get; set; } = new();
        public List<PageComponentFieldValueViewModel> FieldValues { get; set; } = new();
    }

    public class PageComponentFieldValueViewModel
    {
        public int ComponentFieldDefinitionId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public int? LanguageId { get; set; }
        public string? Value { get; set; }
    }

    // ===== Menu =====
    public class MenuItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Url { get; set; }
        public string? Icon { get; set; }
        public int? PageId { get; set; }
        public int? DynamicTableId { get; set; }
        public int? ParentId { get; set; }
        public int SortOrder { get; set; }
        public List<MenuItemRoleViewModel> RolePermissions { get; set; } = new();
        public List<MenuItemViewModel> Children { get; set; } = new();
    }

    public class MenuItemRoleViewModel
    {
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

    // ===== Language =====
    public class LanguageViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
    }

    // ===== Login =====
    public class LoginViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    // ===== Role =====
    public class RoleViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
