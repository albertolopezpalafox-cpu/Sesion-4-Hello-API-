using HelloApi.Application;
using HelloApi.Domain;
using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")] // Esto mapea a /api/health
public class HealthController : ControllerBase
{
    private readonly IHealthService _healthService;

    // El constructor recibe el servicio gracias a la inyección de dependencias (Paso 7)
    public HealthController(IHealthService healthService)
    {
        _healthService = healthService;
    }

    [HttpGet] // Esto mapea a GET /api/health
    public ActionResult<HealthDto> Get()
    {
        var result = _healthService.GetHealth();
        return Ok(result);
    }
}