using System.Security.Claims;
using BibliotecaVirtual.Application.DTOs.Folders;
using BibliotecaVirtual.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaVirtual.API.Controllers;

[ApiController]
[Route("api/folders")]
[Authorize]
public class FoldersController : ControllerBase
{
    private readonly IFolderService _service;

    public FoldersController(IFolderService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Roles =
        "AdministradorBiblioteca,GerenteUniversidad,AsistenteBiblioteca")]
    public async Task<IActionResult> Create(CreateFolderDto dto)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var result = await _service.CreateAsync(dto, userId);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("tree")]
    public async Task<IActionResult> GetTree()
    {
        var result = await _service.GetTreeAsync();

        return Ok(result);
    }


}