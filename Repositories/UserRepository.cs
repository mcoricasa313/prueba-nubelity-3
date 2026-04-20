using Microsoft.EntityFrameworkCore;
using pruebatecnica.nubelity.Data;
using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<AppUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
}
