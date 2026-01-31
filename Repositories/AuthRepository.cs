using Microsoft.EntityFrameworkCore;
using task10.Context;
using task10.Models;

namespace task10.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly HospitalContext _context;

    public AuthRepository(HospitalContext context)
    {
        _context = context;
    }

    public async Task<AppUser?> GetUserByLoginAsync(string login)
    {
        return await _context.AppUsers.FirstOrDefaultAsync(u => u.Login == login);
    }

    public async Task<AppUser?> GetUserByRefreshTokenAsync(string refreshToken)
    {
        return await _context.AppUsers.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
    }

    public async Task AddUserAsync(AppUser user)
    {
        await _context.AppUsers.AddAsync(user);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
