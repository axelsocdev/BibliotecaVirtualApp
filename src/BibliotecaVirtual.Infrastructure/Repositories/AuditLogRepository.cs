using BibliotecaVirtual.Application.Interfaces;
using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Infrastructure.Repositories;

public class AuditLogRepository
    : IAuditLogRepository
{
    private readonly ApplicationDbContext
        _context;

    public AuditLogRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(
        AuditLog log)
    {
        _context.AuditLogs.Add(log);

        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditLog>>
        GetAllAsync()
    {
        return await _context.AuditLogs
            .OrderByDescending(x =>
                x.Timestamp)
            .ToListAsync();
    }
}