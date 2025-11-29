using HelloApi.Infrastructure;
using HelloApi.Domain;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.FileProviders; // Nuevo using necesario
using Xunit;
using System.IO;

namespace HelloApi.Tests;

// CLASE FALSA: Implementa la interfaz IHostEnvironment para el test
public sealed class FakeHostEnvironment : IHostEnvironment
{
    // Corregido: EnvironmentName aparece una sola vez
    public string EnvironmentName { get; set; } = "Testing"; 
    
    public string ApplicationName { get; set; } = "HelloApi.Tests";
    public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
    
    // Agregamos la propiedad faltante para implementar completamente IHostEnvironment (CS0535)
    public IFileProvider ContentRootFileProvider { get; set; } = new PhysicalFileProvider(Directory.GetCurrentDirectory()); 
}

public class VersionServiceTests
{
    [Fact]
    public void GetVersion_ShouldReturnEnvironmentFromHost()
    {
        // Arrange
        var fakeEnv = new FakeHostEnvironment
        {
            EnvironmentName = "Testing" // Establece el entorno que esperamos
        };

        var service = new VersionService(fakeEnv);

        // Act
        VersionDto dto = service.GetVersion();

        // Assert
        Assert.Equal("Testing", dto.Environment);
        // La versión debe ser un string válido, no vacío
        Assert.False(string.IsNullOrWhiteSpace(dto.Version)); 
    }
}