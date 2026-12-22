using cinemaTickets.Models;
using Microsoft.AspNetCore.Identity;

namespace cinemaTickets.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var name = config["Admin:UserName"];
        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
            return;

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roles.RoleExistsAsync("Admin"))
            EnsureSuccess(await roles.CreateAsync(new IdentityRole("Admin")));

        var user = await users.FindByNameAsync(name);
        if (user is null)
        {
            user = new ApplicationUser { UserName = name, FullName = "Administrator", LockoutEnabled = true };
            EnsureSuccess(await users.CreateAsync(user, password));
        }

        if (!await users.IsInRoleAsync(user, "Admin"))
            EnsureSuccess(await users.AddToRoleAsync(user, "Admin"));
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Admin initialization failed: "
                + string.Join("; ", result.Errors.Select(e => e.Code)));
    }
}
