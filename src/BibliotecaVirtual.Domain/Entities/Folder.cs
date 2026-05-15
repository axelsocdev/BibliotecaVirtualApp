namespace BibliotecaVirtual.Domain.Entities;

public class Folder
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Guid? ParentFolderId { get; set; }

    public Folder? ParentFolder { get; set; }

    public ICollection<Folder> SubFolders { get; set; }
        = new List<Folder>();

    public bool IsGlobal { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public Guid CreatedByUserId { get; set; }
}