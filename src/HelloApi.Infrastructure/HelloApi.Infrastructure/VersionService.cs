using HelloApi.Application;
using HelloApi.Domain;
using Microsoft.Extensions.Hosting; // Necesario para IHostEnvironment

namespace HelloApi.Infrastructure;

// Esta clase implementa el contrato IVersionService
public sealed class VersionService : IVersionService
{
    private readonly IHostEnvironment _env;

    // Constructor que recibe el entorno por inyección de dependencias
    public VersionService(IHostEnvironment env)
    {
        _env = env;
    }

    public VersionDto GetVersion()
    {
        // Obtiene la versión del assembly donde vive este servicio
        var version = typeof(VersionService)
            .Assembly
            .GetName()
            .Version?
            .ToString() ?? "1.0.0";

        return new VersionDto(
            Version: version,
            Environment: _env.EnvironmentName // Obtiene el nombre del entorno (e.g., Development)
        );
    }
}