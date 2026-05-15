using BibliotecaVirtual.Application.DTOs.Folders;

namespace BibliotecaVirtual.Application.Interfaces;

public interface IFolderService
{
    Task<FolderResponseDto> CreateAsync(
        CreateFolderDto dto,
        Guid userId);

    Task<List<FolderResponseDto>> GetAllAsync();

    Task<List<FolderTreeDto>> GetTreeAsync();
}