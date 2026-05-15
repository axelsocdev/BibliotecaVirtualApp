namespace BibliotecaVirtual.Application.DTOs.Audit;

public class AuditLogResponseDto
{
    public Guid Id { get; set; }

    public string Action { get; set; }
        = string.Empty;

    public string EntityName { get; set; }
        = string.Empty;

    public string EntityId { get; set; }
        = string.Empty;

    public Guid? PerformedByUserId { get; set; }

    public DateTime Timestamp { get; set; }
}