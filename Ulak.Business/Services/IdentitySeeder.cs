using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Ulak.Business.Options;
using Ulak.Entity.Common;
using Ulak.Entity.Entities;

namespace Ulak.Business.Services
{
    public class IdentitySeeder(
        RoleManager<AppRole> roleManager,
        UserManager<AppUser> userManager,
        IOptions<SeedOptions> options,
        ILogger<IdentitySeeder> logger)
    {
        private readonly SeedOptions _options = options.Value;

        public async Task SeedAsync()
        {
            await SeedRolesAsync();
            await SeedAdminAsync();
        }

        private async Task SeedRolesAsync()
        {
            foreach (var roleName in new[] { RoleNames.Admin, RoleNames.User })
            {
                if (await roleManager.RoleExistsAsync(roleName)) continue;

                var result = await roleManager.CreateAsync(new AppRole { Name = roleName });
                EnsureSucceeded(result, $"role '{roleName}'");
            }
        }

        private async Task SeedAdminAsync()
        {
            if (string.IsNullOrWhiteSpace(_options.AdminEmail) ||
                string.IsNullOrWhiteSpace(_options.AdminPassword))
            {
                logger.LogWarning("Seed:AdminEmail / Seed:AdminPassword not set; skipping admin seed.");
                return;
            }

            if (await userManager.FindByEmailAsync(_options.AdminEmail) is not null) return;

            var admin = new AppUser
            {
                UserName = _options.AdminEmail,
                Email = _options.AdminEmail,
                EmailConfirmed = true,
                FirstName = _options.AdminFirstName,
                LastName = _options.AdminLastName
            };

            EnsureSucceeded(await userManager.CreateAsync(admin, _options.AdminPassword), "admin user");
            EnsureSucceeded(await userManager.AddToRoleAsync(admin, RoleNames.Admin), "admin role assignment");
        }

        private static void EnsureSucceeded(IdentityResult result, string what)
        {
            if (result.Succeeded) return;

            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Seeding {what} failed: {errors}");
        }
    }
}
