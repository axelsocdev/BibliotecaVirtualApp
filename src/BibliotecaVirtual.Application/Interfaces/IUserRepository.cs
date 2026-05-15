using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<List<User>> GetAllAsync();

    Task<User> CreateAsync(User user);

    Task<User?> GetByIdAsync(Guid id);

    Task<User?> GetByEmailWithPasswordAsync(string email);

    Task UpdateAsync(User user);
}