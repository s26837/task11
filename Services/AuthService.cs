using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using task10.DTOs;
using task10.Models;
using task10.Repositories;

namespace task10.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IAuthRepository authRepository, IConfiguration configuration)
    {
        _authRepository = authRepository;
        _configuration = configuration;
    }

    public async Task RegisterAsync(RegisterRequestDto registerRequestDto)
    {
        var existingUser = await _authRepository.GetUserByLoginAsync(registerRequestDto.Login);
        if (existingUser != null)
        {
            throw new ArgumentException("User with this login already exists.");
        }

   
        var user = new AppUser
        {
            Login = registerRequestDto.Login,
            Password = registerRequestDto.Password 
        };

        await _authRepository.AddUserAsync(user);
        await _authRepository.SaveChangesAsync();
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequestDto)
    {
        var user = await _authRepository.GetUserByLoginAsync(loginRequestDto.Login);
        if (user == null || user.Password != loginRequestDto.Password) 
        {
            throw new UnauthorizedAccessException("Invalid login or password.");
        }

        var tokens = GenerateTokens(user);

        user.RefreshToken = tokens.RefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _authRepository.SaveChangesAsync();

        return tokens;
    }

    public async Task<RefreshResponseDto> RefreshAsync(RefreshRequestDto refreshRequestDto)
    {
        var user = await _authRepository.GetUserByRefreshTokenAsync(refreshRequestDto.RefreshToken);
        if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");
        }

        var tokens = GenerateTokens(user);

        user.RefreshToken = tokens.RefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _authRepository.SaveChangesAsync();

        return new RefreshResponseDto
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshToken
        };
    }

    private LoginResponseDto GenerateTokens(AppUser user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"]);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Login)
            }),
            Expires = DateTime.UtcNow.AddMinutes(15),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var accessToken = tokenHandler.CreateToken(tokenDescriptor);
        var refreshToken = Guid.NewGuid().ToString();

        return new LoginResponseDto
        {
            AccessToken = tokenHandler.WriteToken(accessToken),
            RefreshToken = refreshToken
        };
    }
}
