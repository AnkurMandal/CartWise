using CartWise.Api.Entities;
using CartWise.Api.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Data;

/// <summary>Creates the first admin, because nobody can register as one. Runs only in Development.</summary>
public static class AdminSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> passwordHasher, AdminUserSettings? settings)
    {
        if (settings is null || await db.Users.AnyAsync(u => u.Role == UserRoles.Admin))
            return;

        var admin = new User
        {
            Name = settings.Name,
            Email = settings.Email.ToLowerInvariant(),
            Role = UserRoles.Admin,
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, settings.Password);

        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}
