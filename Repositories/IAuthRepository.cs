using task10.Models;

namespace task10.Repositories;

public interface IAuthRepository
{
    Task<AppUser?> GetUserByLoginAsync(string login);
    Task<AppUser?> GetUserByRefreshTokenAsync(string refreshToken);
    Task AddUserAsync(AppUser user);
    Task SaveChangesAsync();
}
