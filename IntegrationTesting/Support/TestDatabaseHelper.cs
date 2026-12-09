using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace IntegrationTesting.Support;

public static class TestDatabaseHelper
{
    public static IConfiguration BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets(typeof(TestDatabaseHelper).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();
    }

    public static string GetConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("LibraryDatabase");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "La cadena de conexión 'ConnectionStrings:LibraryDatabase' para 'biblioteca_test' no está configurada. " +
                "Configúrala con: dotnet user-secrets set \"ConnectionStrings:LibraryDatabase\" \"Server=localhost;Port=3306;Database=biblioteca_test;User=TU_USUARIO;Password=TU_PASSWORD;\" --project IntegrationTesting");
        }

        return connectionString;
    }

    public static LibraryDbcontext CreateDbContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<LibraryDbcontext>()
            .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
            .Options;

        return new LibraryDbcontext(options);
    }
}
