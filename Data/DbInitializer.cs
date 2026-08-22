using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecruitmentPlatform.Data;
using RecruitmentPlatform.Models;

namespace RecruitmentPlatform.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Apply pending migrations (safe for new and existing databases)
            await context.Database.MigrateAsync();

            // Seed System Roles
            string[] roleNames = { "Admin", "Recruiter", "Candidate" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Administrator Account
            var adminEmail = "admin@recruitmentplatform.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Platform",
                    LastName = "Administrator",
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                var adminPassword = config["ADMIN_SEED_PASSWORD"] 
                    ?? Environment.GetEnvironmentVariable("ADMIN_SEED_PASSWORD") 
                    ?? "Admin@1234";

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Seed Master Skill Taxonomy (Dictionary for candidates & recruiters)
            if (!context.Skills.Any())
            {
                var skills = new List<Skill>
                {
                    // Software & Web Engineering
                    new Skill { Name = "C#" },
                    new Skill { Name = "ASP.NET Core" },
                    new Skill { Name = "Entity Framework Core" },
                    new Skill { Name = "SQL Server" },
                    new Skill { Name = "JavaScript" },
                    new Skill { Name = "TypeScript" },
                    new Skill { Name = "Bootstrap 5" },
                    new Skill { Name = "HTML5 / CSS3" },
                    new Skill { Name = "Python" },
                    new Skill { Name = "React" },
                    new Skill { Name = "Docker" },
                    new Skill { Name = "Git" },

                    // Video Editing & Post-Production
                    new Skill { Name = "Adobe Premiere Pro" },
                    new Skill { Name = "After Effects" },
                    new Skill { Name = "DaVinci Resolve" },
                    new Skill { Name = "Final Cut Pro" },
                    new Skill { Name = "Motion Graphics" },
                    new Skill { Name = "Color Grading" },

                    // 3D Design & Modeling
                    new Skill { Name = "Blender" },
                    new Skill { Name = "Autodesk Maya" },
                    new Skill { Name = "3ds Max" },
                    new Skill { Name = "ZBrush" },
                    new Skill { Name = "Substance Painter" },
                    new Skill { Name = "3D Rendering & Lighting" },

                    // Game Development
                    new Skill { Name = "Unreal Engine 5" },
                    new Skill { Name = "Unity 3D" },
                    new Skill { Name = "C++" },
                    new Skill { Name = "Shader Graph" },
                    new Skill { Name = "Game Physics" },
                    new Skill { Name = "Level Design" }
                };

                await context.Skills.AddRangeAsync(skills);
                await context.SaveChangesAsync();
            }

            // NOTE: NO FAKE COMPANIES, RECRUITERS, CANDIDATES, OR JOB OFFERS ARE SEEDED HERE.
            // ALL CONTENT IS GENERATED VIA REAL USER INTERACTIONS ON THE PLATFORM.
        }
    }
}
