using IntegrationTesting.Support;
using Xunit;

namespace IntegrationTesting.StepDefinitions;

[Binding]
public sealed class DatabaseStepDefinitions
{
    [Given("que la base de datos de pruebas está disponible")]
    public async Task GivenQueLaBaseDeDatosDePruebasEstaDisponible()
    {
        var configuration = TestDatabaseHelper.BuildConfiguration();
        var connectionString = TestDatabaseHelper.GetConnectionString(configuration);

        await using var db = TestDatabaseHelper.CreateDbContext(connectionString);
        var canConnect = await db.Database.CanConnectAsync();

        Assert.True(canConnect, "No se pudo conectar a la base de datos de pruebas 'biblioteca_test'.");
    }
}
