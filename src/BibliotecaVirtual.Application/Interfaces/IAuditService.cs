using BibliotecaVirtual.Application.DTOs.Audit;

namespace BibliotecaVirtual.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        string action,
        string entityName,
        string entityId,
        Guid? performedByUserId);

    Task<List<AuditLogResponseDto>> GetAllAsync();
}