namespace BibliotecaVirtual.Domain.Entities;

public class FileRecord
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string OriginalFileName { get; set; }
        = string.Empty;

    public string StoredFileName { get; set; }
        = string.Empty;

    public string Extension { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeInBytes { get; set; }

    public string PhysicalPath { get; set; }
        = string.Empty;

    public Guid FolderId { get; set; }

    public Folder Folder { get; set; } = null!;

    public Guid CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public DateTime? DeletedAt { get; set; }
}