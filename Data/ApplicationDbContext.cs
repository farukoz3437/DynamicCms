using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CmsPanel.Models;

namespace CmsPanel.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Language> Languages { get; set; }
        public DbSet<DynamicTable> DynamicTables { get; set; }
        public DbSet<DynamicField> DynamicFields { get; set; }
        public DbSet<ContentEntry> ContentEntries { get; set; }
        public DbSet<ContentFieldValue> ContentFieldValues { get; set; }
        public DbSet<ComponentDefinition> ComponentDefinitions { get; set; }
        public DbSet<ComponentFieldDefinition> ComponentFieldDefinitions { get; set; }
        public DbSet<Page> Pages { get; set; }
        public DbSet<PageComponent> PageComponents { get; set; }
        public DbSet<PageComponentFieldValue> PageComponentFieldValues { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<MenuItemRole> MenuItemRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // DynamicField -> DynamicTable (belongs to)
            builder.Entity<DynamicField>()
                .HasOne(f => f.DynamicTable)
                .WithMany(t => t.Fields)
                .HasForeignKey(f => f.DynamicTableId)
                .OnDelete(DeleteBehavior.Cascade);

            // DynamicField -> RelatedTable (optional relation)
            builder.Entity<DynamicField>()
                .HasOne(f => f.RelatedTable)
                .WithMany()
                .HasForeignKey(f => f.RelatedTableId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // ContentEntry -> DynamicTable
            builder.Entity<ContentEntry>()
                .HasOne(e => e.DynamicTable)
                .WithMany(t => t.ContentEntries)
                .HasForeignKey(e => e.DynamicTableId)
                .OnDelete(DeleteBehavior.Cascade);

            // ContentFieldValue -> ContentEntry
            builder.Entity<ContentFieldValue>()
                .HasOne(v => v.ContentEntry)
                .WithMany(e => e.FieldValues)
                .HasForeignKey(v => v.ContentEntryId)
                .OnDelete(DeleteBehavior.Cascade);

            // ContentFieldValue -> DynamicField
            builder.Entity<ContentFieldValue>()
                .HasOne(v => v.DynamicField)
                .WithMany(f => f.FieldValues)
                .HasForeignKey(v => v.DynamicFieldId)
                .OnDelete(DeleteBehavior.NoAction);

            // ContentFieldValue -> Language
            builder.Entity<ContentFieldValue>()
                .HasOne(v => v.Language)
                .WithMany()
                .HasForeignKey(v => v.LanguageId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            // ComponentFieldDefinition -> ComponentDefinition
            builder.Entity<ComponentFieldDefinition>()
                .HasOne(f => f.ComponentDefinition)
                .WithMany(c => c.Fields)
                .HasForeignKey(f => f.ComponentDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ComponentFieldDefinition -> RelatedTable
            builder.Entity<ComponentFieldDefinition>()
                .HasOne(f => f.RelatedTable)
                .WithMany()
                .HasForeignKey(f => f.RelatedTableId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // PageComponent -> Page
            builder.Entity<PageComponent>()
                .HasOne(pc => pc.Page)
                .WithMany(p => p.PageComponents)
                .HasForeignKey(pc => pc.PageId)
                .OnDelete(DeleteBehavior.Cascade);

            // PageComponent -> ComponentDefinition
            builder.Entity<PageComponent>()
                .HasOne(pc => pc.ComponentDefinition)
                .WithMany(c => c.PageComponents)
                .HasForeignKey(pc => pc.ComponentDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            // PageComponentFieldValue -> PageComponent
            builder.Entity<PageComponentFieldValue>()
                .HasOne(v => v.PageComponent)
                .WithMany(pc => pc.FieldValues)
                .HasForeignKey(v => v.PageComponentId)
                .OnDelete(DeleteBehavior.Cascade);

            // PageComponentFieldValue -> ComponentFieldDefinition
            builder.Entity<PageComponentFieldValue>()
                .HasOne(v => v.ComponentFieldDefinition)
                .WithMany(f => f.FieldValues)
                .HasForeignKey(v => v.ComponentFieldDefinitionId)
                .OnDelete(DeleteBehavior.NoAction);

            // PageComponentFieldValue -> Language
            builder.Entity<PageComponentFieldValue>()
                .HasOne(v => v.Language)
                .WithMany()
                .HasForeignKey(v => v.LanguageId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            // MenuItem self-referencing (parent-child)
            builder.Entity<MenuItem>()
                .HasOne(m => m.Parent)
                .WithMany(m => m.Children)
                .HasForeignKey(m => m.ParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // MenuItem -> Page
            builder.Entity<MenuItem>()
                .HasOne(m => m.Page)
                .WithMany()
                .HasForeignKey(m => m.PageId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            // MenuItem -> DynamicTable
            builder.Entity<MenuItem>()
                .HasOne(m => m.DynamicTable)
                .WithMany()
                .HasForeignKey(m => m.DynamicTableId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            // MenuItemRole -> MenuItem
            builder.Entity<MenuItemRole>()
                .HasOne(mr => mr.MenuItem)
                .WithMany(m => m.MenuItemRoles)
                .HasForeignKey(mr => mr.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // MenuItemRole -> Role
            builder.Entity<MenuItemRole>()
                .HasOne(mr => mr.Role)
                .WithMany()
                .HasForeignKey(mr => mr.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique indexes
            builder.Entity<DynamicTable>()
                .HasIndex(t => t.Name)
                .IsUnique();

            builder.Entity<Page>()
                .HasIndex(p => p.Slug)
                .IsUnique();

            builder.Entity<Language>()
                .HasIndex(l => l.Code)
                .IsUnique();
        }
    }
}
