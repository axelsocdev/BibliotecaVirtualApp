using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Application.Interfaces;

public interface IFileRepository
{
    Task<FileRecord> CreateAsync(FileRecord file);

    Task<FileRecord?> GetByIdAsync(Guid id);

    Task<List<FileRecord>> GetByFolderIdAsync(Guid folderId);

    Task UpdateAsync(FileRecord file);

    Task<List<FileRecord>> GetExpiredDeletedFilesAsync();
}