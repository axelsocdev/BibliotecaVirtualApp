using BibliotecaVirtual.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaVirtual.API.Controllers;

[ApiController]
[Route("api/auditlogs")]
[Authorize(Roles =
    "AdministradorBiblioteca,GerenteUniversidad")]
public class AuditLogsController
    : ControllerBase
{
    private readonly IAuditService
        _service;

    public AuditLogsController(
        IAuditService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service
            .GetAllAsync();

        return Ok(result);
    }
}