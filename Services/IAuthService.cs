using task10.DTOs;

namespace task10.Services;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequestDto registerRequestDto);
    Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequestDto);
    Task<RefreshResponseDto> RefreshAsync(RefreshRequestDto refreshRequestDto);
}
