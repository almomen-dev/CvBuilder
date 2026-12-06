using CvBuilder.Domain.Entities;
using CvBuilder.Infrastructure.Data;
using CvBuilder.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CvBuilder.Infrastructure.Seed
{
    // Step 3: Seeds initial templates, roles, and demo accounts on application startup.
    // Idempotent: checks if records already exist before inserting.
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<CvBuilderDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();

            // Step 1: Create the MySQL database and schema on first run.
            // EnsureCreated is used because the previous migrations were SQL Server-specific.
            await context.Database.EnsureCreatedAsync();

            // Step 2: Seed 5 Templates (2 Free, 3 Premium) if they don't exist yet
            var desiredTemplates = new List<Template>
            {
                new Template
                {
                    Name = "Modern",
                    Description = "Clean two-tone layout with bold accent headers and clear section dividers.",
                    ThumbnailUrl = "/images/templates/modern.png",
                    IsPremium = false
                },
                new Template
                {
                    Name = "Classic",
                    Description = "Traditional centered header and timeless typography ideal for corporate roles.",
                    ThumbnailUrl = "/images/templates/classic.png",
                    IsPremium = false
                },
                new Template
                {
                    Name = "Minimal",
                    Description = "Ultra-clean whitespace-driven layout for modern tech and design professionals.",
                    ThumbnailUrl = "/images/templates/minimal.png",
                    IsPremium = true
                },
                new Template
                {
                    Name = "Creative",
                    Description = "Vibrant sidebar layout with colored skill badges and visual hierarchy.",
                    ThumbnailUrl = "/images/templates/creative.png",
                    IsPremium = true
                },
                new Template
                {
                    Name = "ATS-Friendly",
                    Description = "Single-column plain-structure layout optimized for Applicant Tracking Systems.",
                    ThumbnailUrl = "/images/templates/ats-friendly.png",
                    IsPremium = true
                }
            };

            foreach (var template in desiredTemplates)
            {
                var exists = await context.Templates.AnyAsync(t => t.Name == template.Name);
                if (!exists)
                {
                    await context.Templates.AddAsync(template);
                }
            }
            await context.SaveChangesAsync();

            // Step 3: Seed Roles ("Admin" and "User")
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Step 4: Seed Admin user from appsettings.json
            var adminEmail = configuration["SeedAccounts:AdminEmail"] ?? "admin@cvbuilder.local";
            var adminPassword = configuration["SeedAccounts:AdminPassword"] ?? "Admin123!ChangeMe";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true,
                    IsPremium = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Step 5: Seed Demo Free user from appsettings.json
            var userEmail = configuration["SeedAccounts:UserEmail"] ?? "user@cvbuilder.local";
            var userPassword = configuration["SeedAccounts:UserPassword"] ?? "User123!ChangeMe";

            var freeUser = await userManager.FindByEmailAsync(userEmail);
            if (freeUser == null)
            {
                freeUser = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    FullName = "Demo Free User",
                    EmailConfirmed = true,
                    IsPremium = false,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(freeUser, userPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(freeUser, "User");
                }
            }
        }
    }
}
