using BibliotecaVirtual.Application.Interfaces;
using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Infrastructure.Repositories;

public class FolderRepository : IFolderRepository
{
    private readonly ApplicationDbContext _context;

    public FolderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Folder> CreateAsync(Folder folder)
    {
        _context.Folders.Add(folder);

        await _context.SaveChangesAsync();

        return folder;
    }

    public async Task<List<Folder>> GetAllAsync()
    {
        return await _context.Folders
            .Where(x => x.IsActive)
            .ToListAsync();
    }

    public async Task<Folder?> GetByIdAsync(Guid id)
    {
        return await _context.Folders
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.IsActive);
    }
}