using BibliotecaVirtual.Application.DTOs.Folders;
using BibliotecaVirtual.Application.Exceptions;
using BibliotecaVirtual.Application.Interfaces;
using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Application.Services;

public class FolderService : IFolderService
{
    private readonly IFolderRepository _repository;

    public FolderService(IFolderRepository repository)
    {
        _repository = repository;
    }

    public async Task<FolderResponseDto> CreateAsync(
        CreateFolderDto dto,
        Guid userId)
    {
        if (dto.ParentFolderId.HasValue)
        {
            var parent = await _repository
                .GetByIdAsync(dto.ParentFolderId.Value);

            if (parent is null)
            {
                throw new BadRequestException(
                    "La carpeta padre no existe."
                );
            }
        }

        var folder = new Folder
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            ParentFolderId = dto.ParentFolderId,
            IsGlobal = dto.IsGlobal,
            CreatedByUserId = userId
        };

        var created = await _repository.CreateAsync(folder);

        return new FolderResponseDto
        {
            Id = created.Id,
            Name = created.Name,
            ParentFolderId = created.ParentFolderId,
            IsGlobal = created.IsGlobal,
            IsActive = created.IsActive,
            CreatedAt = created.CreatedAt
        };
    }

    public async Task<List<FolderResponseDto>> GetAllAsync()
    {
        var folders = await _repository.GetAllAsync();

        return folders.Select(x => new FolderResponseDto
        {
            Id = x.Id,
            Name = x.Name,
            ParentFolderId = x.ParentFolderId,
            IsGlobal = x.IsGlobal,
            IsActive = x.IsActive,
            CreatedAt = x.CreatedAt
        }).ToList();
    }


    public async Task<List<FolderTreeDto>> GetTreeAsync()
    {
        var folders = await _repository.GetAllAsync();

        var rootFolders = folders
            .Where(x => x.ParentFolderId == null)
            .ToList();

        return rootFolders
            .Select(x => BuildTree(x, folders))
            .ToList();
    }

    private FolderTreeDto BuildTree(
    Folder folder,
    List<Folder> allFolders)
    {
        return new FolderTreeDto
        {
            Id = folder.Id,
            Name = folder.Name,
            ParentFolderId = folder.ParentFolderId,
            IsGlobal = folder.IsGlobal,

            SubFolders = allFolders
                .Where(x => x.ParentFolderId == folder.Id)
                .Select(x => BuildTree(x, allFolders))
                .ToList()
        };
    }
}