using HelloApi.Application;
using HelloApi.Domain;

namespace HelloApi.Infrastructure;

// Esta clase implementa el contrato IHealthService
public sealed class HealthService : IHealthService
{
    public HealthDto GetHealth()
    {
        return new HealthDto(
            Status: "OK",
            CheckedAtUtc: DateTime.UtcNow // Genera la hora UTC actual
        );
    }
}