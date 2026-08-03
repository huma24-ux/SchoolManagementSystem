using Microsoft.AspNetCore.Identity;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Roles
            string[] roles = { "Admin", "Teacher", "Student" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Admin user
            var adminEmail = "admin@school.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Sample classes
            if (!context.ClassRooms.Any())
            {
                context.ClassRooms.AddRange(
                    new ClassRoom { ClassName = "Grade 6", Section = "A", Capacity = 40 },
                    new ClassRoom { ClassName = "Grade 7", Section = "A", Capacity = 40 },
                    new ClassRoom { ClassName = "Grade 8", Section = "A", Capacity = 40 },
                    new ClassRoom { ClassName = "Grade 9", Section = "A", Capacity = 35 },
                    new ClassRoom { ClassName = "Grade 10", Section = "A", Capacity = 35 }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
