using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Application.Interfaces;

public interface IAuditLogRepository
{
    Task CreateAsync(AuditLog log);

    Task<List<AuditLog>> GetAllAsync();
}