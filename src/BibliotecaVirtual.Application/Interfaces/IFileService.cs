using BibliotecaVirtual.Application.DTOs.Files;

namespace BibliotecaVirtual.Application.Interfaces;

public interface IFileService
{
    Task<FileResponseDto> UploadAsync(
        UploadFileDto dto,
        Guid userId);

    Task<List<FileResponseDto>> GetByFolderAsync(
        Guid folderId);

    Task<(byte[] Content, string ContentType, string FileName)> DownloadAsync(Guid id);

    Task DeleteAsync(Guid id, Guid userId);

    Task CleanupDeletedFilesAsync();

}