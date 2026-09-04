using CMCS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CMCS.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roleNames = { "Lecturer", "Coordinator", "Manager", "HR" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        await CreateUserAsync(userManager, "lecturer@cmcs.com", "Lecturer");
        await CreateUserAsync(userManager, "manager@cmcs.com", "Manager");
        await CreateUserAsync(userManager, "hr@cmcs.com", "HR");

        var db = serviceProvider.GetRequiredService<AppDbContext>();
        if (!db.SystemSettings.Any(s => s.Key == "ClaimCutoffDay"))
        {
            db.SystemSettings.Add(new SystemSetting
            {
                Key = "ClaimCutoffDay",
                Value = "25",
                Description = "Monthly claim submission cutoff day (1-31)",
                LastUpdated = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }
    }

    private static async Task CreateUserAsync(UserManager<ApplicationUser> userManager, string email, string role)
    {
        if (await userManager.FindByEmailAsync(email) == null)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "Test",
                LastName = role
            };
            var result = await userManager.CreateAsync(user, "Password123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
