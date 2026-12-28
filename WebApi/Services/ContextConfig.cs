using DAL;
using DAL.UserModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Services

{
  
        public static class ContextConfig
        {
            private const string SeedAdminEmail = "admin@gmail.com";
            private const string SeedAdminPassword = "adminZ123456#*";

            public static async Task SeedDataAsync(
                UserManager<ApplicationUser> userManager,
                RoleManager<IdentityRole> roleManager)
            {
                await SeedRolesAsync(roleManager);
                await SeedAdminAsync(userManager);
            }

            private static async Task SeedRolesAsync(
                RoleManager<IdentityRole> roleManager)
            {
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole("Admin"));
                }

                if (!await roleManager.RoleExistsAsync("User"))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole("User"));
                }
            }

            private static async Task SeedAdminAsync(
                UserManager<ApplicationUser> userManager)
            {
                var adminUser =
                    await userManager.FindByEmailAsync(
                        SeedAdminEmail);

                if (adminUser != null)
                    return;

                adminUser = new ApplicationUser
                {
                    UserName = SeedAdminEmail,
                    Email = SeedAdminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    adminUser,
                    SeedAdminPassword);

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        result.Errors.Select(x => x.Description));

                    throw new Exception(
                        $"Failed to create admin user: {errors}");
                }

                var roleResult = await userManager.AddToRoleAsync(
                    adminUser,
                    "Admin");

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        roleResult.Errors.Select(x => x.Description));

                    throw new Exception(
                        $"Failed to assign Admin role: {errors}");
                }
            }
        }
    }

