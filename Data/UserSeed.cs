using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Data;

public static class UserSeed
{
    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(cancellationToken))
            return;

        var hasher = new PasswordHasher<AppUser>();

        var admin = new AppUser { Username = "admin" };
        admin.HashedPassword = hasher.HashPassword(admin, "Admin123!");

        var reader = new AppUser { Username = "lector" };
        reader.HashedPassword = hasher.HashPassword(reader, "Lector123!");

        db.Users.AddRange(admin, reader);
        await db.SaveChangesAsync(cancellationToken);
    }
}
