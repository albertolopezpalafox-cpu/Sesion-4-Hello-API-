using HelloApi.Application;
using HelloApi.Domain;
using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")] // Esto mapea a /api/version
public class VersionController : ControllerBase
{
    private readonly IVersionService _versionService;

    public VersionController(IVersionService versionService)
    {
        _versionService = versionService;
    }

    [HttpGet] // Esto mapea a GET /api/version
    public ActionResult<VersionDto> Get()
    {
        var result = _versionService.GetVersion();
        return Ok(result);
    }
}