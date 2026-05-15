using BibliotecaVirtual.Application.DTOs.Users;

namespace BibliotecaVirtual.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> CreateAsync(CreateUserDto dto);

    Task<List<UserResponseDto>> GetAllAsync();

    Task InactivateAsync(Guid id);
}