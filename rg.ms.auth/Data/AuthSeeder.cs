using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using rg.ms.auth.Data.Entities;

namespace rg.ms.auth.Data
{
    public class AuthSeeder
    {
        private readonly IServiceProvider _serviceProvider;

        public AuthSeeder(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task SeedAsync()
        {
            var userManager = _serviceProvider.GetRequiredService<UserManager<Auth>>();
            var roleManager = _serviceProvider.GetRequiredService<RoleManager<AuthRole>>();
            var logger = _serviceProvider.GetRequiredService<ILogger<AuthSeeder>>();

            string adminEmail = "admin@mail.com";
            string adminPassword = "Admin123!";
            string adminUsername = "admin";
            string roleName = "Admin";

            // Cek & buat role
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new AuthRole { Name = roleName });
            }

            // Cek & buat user
            var user = await userManager.FindByEmailAsync(adminEmail);
            if (user == null)
            {
                user = new Auth
                {
                    UserName = adminUsername,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, adminPassword);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        logger.LogError($"Error creating user: {error.Description}");
                    }
                    return;
                }

                await userManager.AddToRoleAsync(user, roleName);
            }

            logger.LogInformation("Seeder selesai: admin user dan role tersedia.");
            using var scope = _serviceProvider.CreateScope();
            var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

            if (await manager.FindByClientIdAsync("my-client") == null)
            {
                await manager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = "my-client",
                    ClientSecret = "my-secret", // Hanya untuk confidential clients
                    DisplayName = "My Client App",
                    Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.Password,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Scopes.OpenId,
                    OpenIddictConstants.Scopes.OfflineAccess
                }
                });
            }
        }
    }
}
