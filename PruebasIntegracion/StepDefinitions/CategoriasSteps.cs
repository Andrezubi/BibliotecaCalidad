using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using PruebasIntegracion.Pages.Autores;
using PruebasIntegracion.Pages.Categorias;
using PruebasIntegracion.Pages.Common;
using PruebasIntegracion.Support;
using Xunit;

namespace PruebasIntegracion.StepDefinitions;

[Binding]
[Scope(Tag = "categorias")]
public sealed class CategoriasSteps
{
    private static readonly SemaphoreSlim CategoryScenarioGate = new(1, 1);
    private bool _gateAcquired;
    private readonly string _connectionString;
    private readonly LoginPage _loginPage;
    private readonly NavigationPage _navigationPage;
    private readonly CategoriasPage _categoriasPage;

    private readonly List<byte> _createdCategoryIds = new();
    private User? _librarian;
    private bool _loggedIn;

    private string _name = string.Empty;
    private string? _description;
    private byte? _targetCategoryId;
    private UiFormSubmitResult? _submitResult;
    private int _listedCount;

    public CategoriasSteps(IPage page)
    {
        _loginPage = new LoginPage(page);
        _navigationPage = new NavigationPage(page);
        _categoriasPage = new CategoriasPage(page);

        var configuration = TestDatabaseHelper.BuildConfiguration();
        _connectionString = TestDatabaseHelper.GetConnectionString(configuration);
        var database = new MySqlConnector.MySqlConnectionStringBuilder(_connectionString).Database;
        if (!string.Equals(database, "biblioteca_test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Las pruebas de categorías requieren la base de datos biblioteca_test.");
    }

    [BeforeScenario("categorias")]
    public async Task SerializeCategoryScenarioAsync()
    {
        await CategoryScenarioGate.WaitAsync();
        _gateAcquired = true;
    }

    [AfterScenario("categorias")]
    public async Task CleanupAsync()
    {
        try
        {
            await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
            if (_createdCategoryIds.Count > 0)
            {
                var categories = await db.Categories
                    .Where(c => _createdCategoryIds.Contains(c.Id))
                    .ToListAsync();
                if (categories.Count > 0)
                {
                    db.Categories.RemoveRange(categories);
                    await db.SaveChangesAsync();
                }
            }

            if (_librarian is not null)
            {
                await TestDatabaseHelper.DeleteUserIfExistsAsync(_connectionString, _librarian.Id);
            }
        }
        finally
        {
            if (_gateAcquired)
            {
                CategoryScenarioGate.Release();
                _gateAcquired = false;
            }
        }
    }

    private async Task EnsureAuthenticatedOnCategoriesPageAsync()
    {
        if (!_loggedIn)
        {
            _librarian = await TestDatabaseHelper.CreateTempLibrarianAsync(_connectionString);
            await _loginPage.LoginAsync(_librarian.Username, TestDatabaseHelper.DefaultTestPassword);
            _loggedIn = true;
        }

        await _navigationPage.GoToCategoriesAsync();
    }

    // -------------------------
    // SELECT
    // -------------------------
    [Given("que existe al menos una categoría activa registrada en la base de datos")]
    public async Task GivenQueExisteAlMenosUnaCategoriaActiva()
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        if (!await db.Categories.AnyAsync(c => c.IsActive == true))
        {
            var suffix = Guid.NewGuid().ToString("N")[..6];
            var category = new Category
            {
                Name = $"CatSel_{suffix}",
                Description = "Categoría para Select UI",
                IsActive = true
            };
            db.Categories.Add(category);
            await db.SaveChangesAsync();
            _createdCategoryIds.Add(category.Id);
        }
    }

    [When("solicito el listado de todas las categorías")]
    public async Task WhenSolicitoElListadoDeTodasLasCategorias()
    {
        await EnsureAuthenticatedOnCategoriesPageAsync();
        _listedCount = await _categoriasPage.GetListedCategoriesCountAsync();
    }

    [Then("el sistema debe devolver al menos una categoría activa")]
    public void ThenElSistemaDebeDevolverAlMenosUnaCategoriaActiva()
    {
        Assert.True(_listedCount > 0, "La tabla de categorías en la UI no mostró ninguna categoría activa.");
    }

    // -------------------------
    // DELETE
    // -------------------------
    [Given("que existe una categoría activa registrada previamente")]
    public async Task GivenQueExisteUnaCategoriaActivaRegistradaPreviamente()
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var category = new Category
        {
            Name = $"CatPre_{suffix}",
            Description = "Categoría previa UI",
            IsActive = true
        };
        db.Categories.Add(category);
        await db.SaveChangesAsync();

        _targetCategoryId = category.Id;
        _createdCategoryIds.Add(category.Id);
    }

    [When("elimino la categoría de la base de datos")]
    public async Task WhenEliminoLaCategoria()
    {
        Assert.NotNull(_targetCategoryId);
        await EnsureAuthenticatedOnCategoriesPageAsync();
        await _categoriasPage.DeleteByIdAsync(_targetCategoryId!.Value);
    }

    [Then("la eliminación de la categoría debe ser exitosa y la categoría debe quedar inactiva")]
    public async Task ThenLaEliminacionDebeSerExitosa()
    {
        Assert.NotNull(_targetCategoryId);
        Assert.False(await _categoriasPage.IsCategoryIdVisibleInTableAsync(_targetCategoryId!.Value));

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var deleted = await db.Categories.FirstOrDefaultAsync(c => c.Id == _targetCategoryId);
        Assert.NotNull(deleted);
        Assert.False(deleted!.IsActive);
    }

    // -------------------------
    // PAIRWISE (INSERT & UPDATE)
    // -------------------------
    [Given("que preparo los datos Pairwise de categoría con nombre {string} y descripción {string}")]
    public void GivenQuePreparoLosDatosPairwiseDeCategoria(string nombre, string descripcion)
    {
        _name = ExpandToken(nombre) ?? string.Empty;
        _description = ExpandToken(descripcion);
    }

    [When("ejecuto el registro Pairwise de la categoría")]
    public async Task WhenEjecutoElRegistroPairwiseDeLaCategoria()
    {
        await EnsureAuthenticatedOnCategoriesPageAsync();
        await _categoriasPage.OpenCreateFormAsync();
        _submitResult = await _categoriasPage.FillAndSubmitAsync(_name, _description);

        if (_submitResult.Accepted)
        {
            await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
            var created = await db.Categories
                .Where(c => c.Name == _name.Trim() && c.IsActive == true)
                .OrderByDescending(c => c.Id)
                .FirstOrDefaultAsync();
            if (created is not null)
                _createdCategoryIds.Add(created.Id);
        }
    }

    [Then("el registro Pairwise de la categoría debe ser {string}")]
    public void ThenElRegistroPairwiseDebeSer(string resultado)
    {
        AssertPairwiseOutcome(resultado);
    }

    [When("ejecuto la actualización Pairwise de la categoría")]
    public async Task WhenEjecutoLaActualizacionPairwiseDeLaCategoria()
    {
        Assert.NotNull(_targetCategoryId);
        await EnsureAuthenticatedOnCategoriesPageAsync();
        await _categoriasPage.OpenEditFormByIdAsync(_targetCategoryId!.Value);
        _submitResult = await _categoriasPage.FillAndSubmitAsync(_name, _description);
    }

    [Then("la actualización Pairwise de la categoría debe ser {string}")]
    public void ThenLaActualizacionPairwiseDebeSer(string resultado)
    {
        AssertPairwiseOutcome(resultado);
    }

    private void AssertPairwiseOutcome(string resultado)
    {
        Assert.NotNull(_submitResult);
        var expectedAccepted = string.Equals(resultado, "Aceptado", StringComparison.OrdinalIgnoreCase);

        if (expectedAccepted)
        {
            Assert.True(_submitResult!.Accepted, $"Se esperaba Aceptado pero fue rechazado: {_submitResult.ErrorMessage}");
        }
        else
        {
            Assert.False(_submitResult!.Accepted, "Se esperaba Rechazado pero el formulario fue aceptado.");
        }
    }

    private static string? ExpandToken(string token)
    {
        return token switch
        {
            "null" => null,
            "Vacío" => string.Empty,
            "A×49" or "A*49" => new string('A', 49),
            "A×50" or "A*50" => new string('A', 50),
            "A×51" or "A*51" => new string('A', 51),
            "A×499" or "A*499" => new string('A', 499),
            "A×500" or "A*500" => new string('A', 500),
            "A×501" or "A*501" => new string('A', 501),
            _ => token
        };
    }
}
