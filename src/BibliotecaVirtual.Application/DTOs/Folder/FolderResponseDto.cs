namespace BibliotecaVirtual.Application.DTOs.Folders;

public class FolderResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Guid? ParentFolderId { get; set; }

    public bool IsGlobal { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}