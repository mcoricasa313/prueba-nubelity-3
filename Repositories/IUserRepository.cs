using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Repositories;

public interface IUserRepository
{
    Task<AppUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
