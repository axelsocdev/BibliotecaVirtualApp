using BibliotecaVirtual.Application.Interfaces;
using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Infrastructure.Repositories;

public class FileRepository : IFileRepository
{
    private readonly ApplicationDbContext _context;

    public FileRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<FileRecord> CreateAsync(FileRecord file)
    {
        _context.Files.Add(file);

        await _context.SaveChangesAsync();

        return file;
    }

    public async Task<FileRecord?> GetByIdAsync(Guid id)
    {
        return await _context.Files
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.IsActive);
    }

    public async Task<List<FileRecord>> GetByFolderIdAsync(Guid folderId)
    {
        return await _context.Files
            .Where(x =>
                x.FolderId == folderId &&
                x.IsActive)
            .ToListAsync();
    }

    public async Task UpdateAsync(FileRecord file)
    {
        _context.Files.Update(file);

        await _context.SaveChangesAsync();
    }

    public async Task<List<FileRecord>>
    GetExpiredDeletedFilesAsync()
    {
        var limitDate =
            DateTime.UtcNow.AddMinutes(-2);

        return await _context.Files
            .Where(x =>
                !x.IsActive &&
                x.DeletedAt != null &&
                x.DeletedAt <= limitDate)
            .ToListAsync();
    }
}