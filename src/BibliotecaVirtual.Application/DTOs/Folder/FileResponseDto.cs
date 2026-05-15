namespace BibliotecaVirtual.Application.DTOs.Files;

public class FileResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string OriginalFileName { get; set; }
        = string.Empty;

    public string Extension { get; set; } = string.Empty;

    public long SizeInBytes { get; set; }

    public Guid FolderId { get; set; }

    public DateTime CreatedAt { get; set; }
}