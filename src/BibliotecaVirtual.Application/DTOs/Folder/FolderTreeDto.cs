namespace BibliotecaVirtual.Application.DTOs.Folders;

public class FolderTreeDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Guid? ParentFolderId { get; set; }

    public bool IsGlobal { get; set; }

    public List<FolderTreeDto> SubFolders { get; set; }
        = [];
}