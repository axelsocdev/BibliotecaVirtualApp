using BibliotecaVirtual.Application.Interfaces;
using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Application.DTOs.Audit;

namespace BibliotecaVirtual.Application.Services;

public class AuditService : IAuditService
{
    private readonly IAuditLogRepository
        _repository;

    public AuditService(
        IAuditLogRepository repository)
    {
        _repository = repository;
    }

    public async Task LogAsync(
        string action,
        string entityName,
        string entityId,
        Guid? performedByUserId)
    {
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),

            Action = action,

            EntityName = entityName,

            EntityId = entityId,

            PerformedByUserId =
                performedByUserId,

            Timestamp = DateTime.UtcNow
        };

        await _repository.CreateAsync(log);
    }

    public async Task<
    List<AuditLogResponseDto>>
    GetAllAsync()
    {
        var logs = await _repository
            .GetAllAsync();

        return logs.Select(x =>
            new AuditLogResponseDto
            {
                Id = x.Id,

                Action = x.Action,

                EntityName = x.EntityName,

                EntityId = x.EntityId,

                PerformedByUserId =
                    x.PerformedByUserId,

                Timestamp = x.Timestamp
            }).ToList();
    }
}