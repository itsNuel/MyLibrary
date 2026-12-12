using Microsoft.AspNetCore.Identity;
using MyLibrary.Models;

namespace MyLibrary.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "Staff" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ",
                            result.Errors.Select(error => error.Description));

                        throw new InvalidOperationException(
                            $"Could not create the {role} role: {errors}");
                    }
                }
            }
        }

        public static async Task SeedUsersAsync(
            IServiceProvider services, IConfiguration configuration, bool requirePasswords)
        {
            using var scope = services.CreateScope();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Staff" };

            foreach (var role in roles)
            {
                var username = role.ToLowerInvariant();
                var existingUser = await userManager.FindByNameAsync(username);

                if (existingUser != null)
                {
                    if (!await userManager.IsInRoleAsync(existingUser, role))
                    {
                        throw new InvalidOperationException(
                            $"The existing {username} account is not in the {role} role.");
                    }

                    continue;
                }

                var password = configuration[$"SeedUsers:{role}:Password"];

                if (string.IsNullOrWhiteSpace(password))
                {
                    // Locally a missing password is a setup mistake, so stop with a clear error.
                    // On a live server, no password simply means this account is not created.
                    if (requirePasswords)
                    {
                        throw new InvalidOperationException(
                            $"A password for the {role} test account is missing.");
                    }

                    continue;
                }

                var email = configuration[$"SeedUsers:{role}:Email"];

                var user = new ApplicationUser
                {
                    UserName = username,
                    Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
                    FirstName = role,
                    LastName = "User"
                };

                var createResult = await userManager.CreateAsync(user, password);

                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ",
                        createResult.Errors.Select(error => error.Description));

                    throw new InvalidOperationException(
                        $"Could not create the {username} account: {errors}");
                }

                var roleResult = await userManager.AddToRoleAsync(user, role);

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(", ",
                        roleResult.Errors.Select(error => error.Description));
                    var deleteResult = await userManager.DeleteAsync(user);

                    if (!deleteResult.Succeeded)
                    {
                        var deleteErrors = string.Join(", ",
                            deleteResult.Errors.Select(error => error.Description));

                        throw new InvalidOperationException(
                            $"Could not assign {role}: {errors}. " +
                            $"Could not remove the incomplete account: {deleteErrors}");
                    }

                    throw new InvalidOperationException(
                        $"Could not assign {role} to {username}: {errors}");
                }
            }
        }
    }
}