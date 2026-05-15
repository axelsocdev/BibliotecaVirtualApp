using BibliotecaVirtual.Application.DTOs.Users;
using BibliotecaVirtual.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BibliotecaVirtual.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]

public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }


    [HttpPost]
    [Authorize(Roles = "AdministradorBiblioteca,GerenteUniversidad")]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        var result = await _service.CreateAsync(dto);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(result);
    }

    [HttpPatch("{id}/inactivate")]
    public async Task<IActionResult> Inactivate(Guid id)
    {
        await _service.InactivateAsync(id);

        return Ok(new
        {
            message = "Usuario inactivado correctamente."
        });
    }


}