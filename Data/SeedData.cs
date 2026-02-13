using Microsoft.AspNetCore.Identity;
using CmsPanel.Models;

namespace CmsPanel.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Seed Roles
            string[] roles = { "Admin", "Editor", "Viewer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@cms.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // Seed Languages
            if (!context.Languages.Any())
            {
                context.Languages.AddRange(
                    new Language { Code = "tr", Name = "Türkçe", IsDefault = true, IsActive = true },
                    new Language { Code = "en", Name = "English", IsDefault = false, IsActive = true },
                    new Language { Code = "de", Name = "Deutsch", IsDefault = false, IsActive = true }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
