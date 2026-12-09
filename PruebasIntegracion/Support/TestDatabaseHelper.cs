using Backend.Infrastructure.Security;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace PruebasIntegracion.Support;

public static class TestDatabaseHelper
{
    public const string DefaultTestPassword = "TestUser123!";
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
                "Configúrala con: dotnet user-secrets set \"ConnectionStrings:LibraryDatabase\" \"Server=localhost;Port=3306;Database=biblioteca_test;User=TU_USUARIO;Password=TU_PASSWORD;\" --project PruebasIntegracion");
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

    public static async Task<User> CreateTempLibrarianAsync(string connectionString)
    {
        await using var db = CreateDbContext(connectionString);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var passwordService = new PasswordService();

        var user = new User
        {
            Ci = Random.Shared.Next(50_000_000, 99_999_998),
            FirstName = "Biblio",
            LastName = "UI",
            Username = $"ui_lib_{suffix}",
            PasswordHash = passwordService.HashPassword(DefaultTestPassword),
            Role = "Librarian",
            IsLibraryComputerUser = false,
            Status = "Active",
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public static async Task DeleteUserIfExistsAsync(string connectionString, uint userId)
    {
        await using var db = CreateDbContext(connectionString);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is not null)
        {
            db.Users.Remove(user);
            await db.SaveChangesAsync();
        }
    }
}
