using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Application.Interfaces;

public interface IFolderRepository
{
    Task<Folder> CreateAsync(Folder folder);

    Task<List<Folder>> GetAllAsync();

    Task<Folder?> GetByIdAsync(Guid id);
}