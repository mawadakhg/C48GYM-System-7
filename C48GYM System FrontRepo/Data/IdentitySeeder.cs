using C48GYM_System_FrontRepo.Constants;
using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Data
{
    public static class IdentitySeeder
    {
        private const string DefaultPassword = "P@ssw0rd";

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { AppRoles.SuperAdmin, AppRoles.Admin })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            await SeedUserAsync(userManager, "superadmin", "superadmin@gym.com", "Super", "Admin", AppRoles.SuperAdmin);
            await SeedUserAsync(userManager, "admin", "admin@gym.com", "Gym", "Admin", AppRoles.Admin);
        }

        private static async Task SeedUserAsync(
            UserManager<ApplicationUser> userManager,
            string userName,
            string email,
            string firstName,
            string lastName,
            string role)
        {
            if (await userManager.FindByEmailAsync(email) is not null) return;

            var user = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, DefaultPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, role);
        }
    }
}
