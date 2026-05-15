using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Application.DTOs.Folders;

public class CreateFolderDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public Guid? ParentFolderId { get; set; }

    public bool IsGlobal { get; set; }
}