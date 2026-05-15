using BibliotecaVirtual.Application.DTOs.Files;
using BibliotecaVirtual.Application.Exceptions;
using BibliotecaVirtual.Application.Interfaces;
using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Application.Services;

public class FileService : IFileService
{
    private readonly IFileRepository _repository;

    private readonly IFolderRepository _folderRepository;

    private readonly string[] AllowedExtensions =
    [
        ".pdf",
        ".docx",
        ".pptx",
        ".xlsx",
        ".mov",
        ".mp3",
        ".avi"
    ];

    private const long MaxDocumentSize =
        10 * 1024 * 1024;

    private const long MaxMediaSize =
        100 * 1024 * 1024;

    private readonly IAuditService _auditService;

    public FileService(
        IFileRepository repository,
        IFolderRepository folderRepository,
        IAuditService auditService)
    {
        _repository = repository;
        _folderRepository = folderRepository;
        _auditService = auditService;
    }

    public async Task<FileResponseDto> UploadAsync(
        UploadFileDto dto,
        Guid userId)
    {
        var folder = await _folderRepository
            .GetByIdAsync(dto.FolderId);

        if (folder is null)
        {
            throw new BadRequestException(
                "La carpeta no existe."
            );
        }

        var extension = Path
            .GetExtension(dto.File.FileName)
            .ToLower();

        if (!AllowedExtensions.Contains(extension))
        {
            throw new BadRequestException(
                "Extensión no permitida."
            );
        }

        bool isMedia =
            extension == ".mov" ||
            extension == ".mp3" ||
            extension == ".avi";

        var maxSize =
            isMedia
                ? MaxMediaSize
                : MaxDocumentSize;

        if (dto.File.Length > maxSize)
        {
            throw new BadRequestException(
                "El archivo excede el tamaño permitido."
            );
        }

        var storageFolder =
            isMedia
                ? extension == ".mp3"
                    ? "audios"
                    : "videos"
                : "documents";

        var storedFileName =
            $"{Guid.NewGuid()}{extension}";

        var rootPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "storage",
            storageFolder
        );

        Directory.CreateDirectory(rootPath);

        var physicalPath = Path.Combine(
            rootPath,
            storedFileName
        );

        using (var stream =
               new FileStream(
                   physicalPath,
                   FileMode.Create))
        {
            await dto.File.CopyToAsync(stream);
        }

        var fileRecord = new FileRecord
        {
            Id = Guid.NewGuid(),

            Name = dto.Name,

            Description = dto.Description,

            OriginalFileName = dto.File.FileName,

            StoredFileName = storedFileName,

            Extension = extension,

            ContentType = dto.File.ContentType,

            SizeInBytes = dto.File.Length,

            PhysicalPath = physicalPath,

            FolderId = dto.FolderId,

            CreatedByUserId = userId
        };

        var created = await _repository
            .CreateAsync(fileRecord);

        await _auditService.LogAsync(
            "UPLOAD_FILE",
            nameof(FileRecord),
            created.Id.ToString(),
            userId
        );


        return new FileResponseDto
        {
            Id = created.Id,

            Name = created.Name,

            Description = created.Description,

            OriginalFileName =
                created.OriginalFileName,

            Extension = created.Extension,

            SizeInBytes = created.SizeInBytes,

            FolderId = created.FolderId,

            CreatedAt = created.CreatedAt
        };
    }

    public async Task<List<FileResponseDto>>
        GetByFolderAsync(Guid folderId)
    {
        var files = await _repository
            .GetByFolderIdAsync(folderId);

        return files.Select(x =>
            new FileResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                OriginalFileName =
                    x.OriginalFileName,
                Extension = x.Extension,
                SizeInBytes = x.SizeInBytes,
                FolderId = x.FolderId,
                CreatedAt = x.CreatedAt
            }).ToList();
    }


    public async Task<(byte[] Content, string ContentType, string FileName)>
    DownloadAsync(Guid id)
    {
        var file = await _repository.GetByIdAsync(id);

        if (file is null)
        {
            throw new NotFoundException(
                "Archivo no encontrado."
            );
        }

        if (!System.IO.File.Exists(file.PhysicalPath))
        {
            throw new NotFoundException(
                "El archivo físico no existe."
            );
        }

        var content = await System.IO.File
            .ReadAllBytesAsync(file.PhysicalPath);

        return (
            content,
            file.ContentType,
            file.OriginalFileName
        );
    }


    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var file = await _repository
            .GetByIdAsync(id);

        if (file is null)
        {
            throw new NotFoundException(
                "Archivo no encontrado."
            );
        }

        file.IsActive = false;

        file.DeletedAt = DateTime.UtcNow;

        await _auditService.LogAsync(
            "DELETE_FILE",
            nameof(FileRecord),
            file.Id.ToString(),
            userId
        );

        await _repository.UpdateAsync(file);
    }
    public async Task CleanupDeletedFilesAsync()
    {
        var expiredFiles = await _repository
            .GetExpiredDeletedFilesAsync();

        foreach (var file in expiredFiles)
        {
            if (System.IO.File.Exists(
                file.PhysicalPath))
            {
                System.IO.File.Delete(
                    file.PhysicalPath);
            }

            await _repository.UpdateAsync(file);
        }
    }
}