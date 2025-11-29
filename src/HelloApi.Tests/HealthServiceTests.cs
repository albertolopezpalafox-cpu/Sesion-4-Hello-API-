using HelloApi.Infrastructure;
using Xunit;
using System; 

namespace HelloApi.Tests;

public class HealthServiceTests
{
    [Fact]
    public void GetHealth_ShouldReturnStatusOk()
    {
        // Arrange (Preparación: crear el objeto a probar)
        var service = new HealthService();

        // Act (Acción: ejecutar el método)
        var result = service.GetHealth();

        // Assert (Verificación: checar los resultados)
        Assert.Equal("OK", result.Status);
        // Verifica que la hora sea actual o anterior (prueba que se generó un valor real)
        Assert.True(result.CheckedAtUtc <= DateTime.UtcNow); 
    }
}