namespace BibliotecaVirtual.Domain.Entities;

public class AuditLog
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
        = DateTime.UtcNow;
}