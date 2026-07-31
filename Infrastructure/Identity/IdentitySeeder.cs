using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        IPasswordHasherService passwordHasher)
    {
        if (await context.Users.AnyAsync())
        {
            return;
        }

        var admin = new User
        {
            Username = "admin",
            Role = "Admin",
            IsActive = true,
            CreatedOn = DateTime.UtcNow
        };

        admin.PasswordHash = passwordHasher.HashPassword(
            admin,
            "Admin@123");

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}