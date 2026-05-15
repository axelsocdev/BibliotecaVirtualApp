using System.Security.Claims;
using BibliotecaVirtual.Application.DTOs.Files;
using BibliotecaVirtual.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaVirtual.API.Controllers;

[ApiController]
[Route("api/files")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IFileService _service;

    public FilesController(IFileService service)
    {
        _service = service;
    }

    [HttpPost("upload")]
    [Authorize(Roles =
        "AdministradorBiblioteca,GerenteUniversidad,AsistenteBiblioteca")]
    public async Task<IActionResult> Upload(
        [FromForm] UploadFileDto dto)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var result = await _service
            .UploadAsync(dto, userId);

        return Ok(result);
    }

    [HttpGet("folder/{folderId}")]
    public async Task<IActionResult> GetByFolder(
        Guid folderId)
    {
        var result = await _service
            .GetByFolderAsync(folderId);

        return Ok(result);
    }

    [HttpGet("{id}/download")]
    public async Task<IActionResult> Download(
        Guid id)
    {
        var result = await _service
            .DownloadAsync(id);

        return File(
            result.Content,
            result.ContentType,
            result.FileName
        );
    }

    [HttpDelete("{id}")]
    [Authorize(Roles =
        "AdministradorBiblioteca,GerenteUniversidad")]
    public async Task<IActionResult> Delete(
        Guid id)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        await _service.DeleteAsync(
            id,
            userId);

        return NoContent();
    }
}