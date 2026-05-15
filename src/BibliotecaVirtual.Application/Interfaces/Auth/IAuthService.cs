using BibliotecaVirtual.Application.DTOs.Auth;

namespace BibliotecaVirtual.Application.Interfaces.Auth;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
}