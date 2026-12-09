using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using PruebasIntegracion.Pages.Autores;
using PruebasIntegracion.Pages.Common;
using PruebasIntegracion.Support;
using Xunit;

namespace PruebasIntegracion.StepDefinitions;

[Binding]
[Scope(Tag = "autores")]
public sealed class AutoresSteps
{
    private static readonly SemaphoreSlim AuthorScenarioGate = new(1, 1);
    private bool _gateAcquired;
    private readonly string _connectionString;
    private readonly IPage _page;
    private readonly LoginPage _loginPage;
    private readonly NavigationPage _navigationPage;
    private readonly AutoresPage _autoresPage;

    private readonly List<uint> _createdAuthorIds = new();
    private User? _librarian;
    private bool _loggedIn;

    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private uint? _targetAuthorId;
    private string _originalFirstName = string.Empty;
    private string _originalLastName = string.Empty;
    private UiFormSubmitResult? _submitResult;
    private int _listedCount;

    public AutoresSteps(IPage page)
    {
        _page = page;
        _loginPage = new LoginPage(page);
        _navigationPage = new NavigationPage(page);
        _autoresPage = new AutoresPage(page);

        var configuration = TestDatabaseHelper.BuildConfiguration();
        _connectionString = TestDatabaseHelper.GetConnectionString(configuration);
        var database = new MySqlConnector.MySqlConnectionStringBuilder(_connectionString).Database;
        if (!string.Equals(database, "biblioteca_test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Las pruebas de autores requieren la base de datos biblioteca_test.");
    }

    [BeforeScenario("autores")]
    public async Task SerializeAuthorScenarioAsync()
    {
        await AuthorScenarioGate.WaitAsync();
        _gateAcquired = true;
    }

    [AfterScenario("autores")]
    public async Task CleanupAsync()
    {
        try
        {
            await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
            if (_createdAuthorIds.Count > 0)
            {
                var authors = await db.Authors
                    .Where(a => _createdAuthorIds.Contains(a.Id))
                    .ToListAsync();
                if (authors.Count > 0)
                {
                    db.Authors.RemoveRange(authors);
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
                AuthorScenarioGate.Release();
                _gateAcquired = false;
            }
        }
    }

    private async Task EnsureAuthenticatedOnAuthorsPageAsync()
    {
        if (!_loggedIn)
        {
            _librarian = await TestDatabaseHelper.CreateTempLibrarianAsync(_connectionString);
            await _loginPage.LoginAsync(_librarian.Username, TestDatabaseHelper.DefaultTestPassword);
            _loggedIn = true;
        }

        await _navigationPage.GoToAuthorsAsync();
    }

    // -------------------------
    // INSERT
    // -------------------------
    [Given("que se tienen los datos de un nuevo autor con nombre {string} y apellido {string}")]
    public void GivenQueSeTienenLosDatosDeUnNuevoAutor(string nombre, string apellido)
    {
        _firstName = nombre;
        _lastName = apellido;
    }

    [When("guardo el autor en la base de datos")]
    public async Task WhenGuardoElAutorEnLaBaseDeDatos()
    {
        await EnsureAuthenticatedOnAuthorsPageAsync();
        await _autoresPage.OpenCreateFormAsync();
        _submitResult = await _autoresPage.FillAndSubmitAsync(_firstName, _lastName);
    }

    [Then("el sistema debe devolver un Id de autor válido")]
    public async Task ThenElSistemaDebeDevolverUnIdDeAutorValido()
    {
        Assert.NotNull(_submitResult);
        Assert.True(_submitResult!.Accepted, _submitResult.ErrorMessage);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var created = await db.Authors
            .Where(a => a.FirstName == _firstName.Trim() && a.LastName == _lastName.Trim() && a.IsActive == true)
            .OrderByDescending(a => a.Id)
            .FirstOrDefaultAsync();

        Assert.NotNull(created);
        Assert.True(created!.Id > 0);
        _targetAuthorId = created.Id;
        _createdAuthorIds.Add(created.Id);
    }

    [Then("el autor con nombre {string} y apellido {string} debe existir activo en la base de datos")]
    public async Task ThenElAutorDebeExistirActivo(string nombre, string apellido)
    {
        var visible = await _autoresPage.IsAuthorVisibleInTableAsync(nombre.Trim(), apellido.Trim());
        Assert.True(visible, $"El autor '{nombre} {apellido}' no apareció en la tabla de la UI.");

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var exists = await db.Authors.AnyAsync(a =>
            a.FirstName == nombre.Trim() && a.LastName == apellido.Trim() && a.IsActive == true);
        Assert.True(exists);
    }

    [When("intento guardar el autor en la base de datos")]
    public async Task WhenIntentoGuardarElAutor()
    {
        await EnsureAuthenticatedOnAuthorsPageAsync();
        await _autoresPage.OpenCreateFormAsync();
        _submitResult = await _autoresPage.FillAndSubmitAsync(_firstName, _lastName);
    }

    [Then("el sistema debe rechazar el registro del autor por validación de datos")]
    public void ThenElSistemaDebeRechazarElRegistro()
    {
        Assert.NotNull(_submitResult);
        Assert.False(_submitResult!.Accepted);
    }

    // -------------------------
    // UPDATE
    // -------------------------
    [Given("que existe un autor activo registrado previamente")]
    public async Task GivenQueExisteUnAutorActivoRegistradoPreviamente()
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var author = new Author
        {
            FirstName = $"AutorPre_{suffix}",
            LastName = $"Test_{suffix}",
            IsActive = true
        };
        db.Authors.Add(author);
        await db.SaveChangesAsync();

        _targetAuthorId = author.Id;
        _originalFirstName = author.FirstName;
        _originalLastName = author.LastName;
        _createdAuthorIds.Add(author.Id);
    }

    [When("actualizo el autor con nombre {string} y apellido {string}")]
    public async Task WhenActualizoElAutor(string nuevoNombre, string nuevoApellido)
    {
        Assert.NotNull(_targetAuthorId);
        await EnsureAuthenticatedOnAuthorsPageAsync();
        await _autoresPage.OpenEditFormByIdAsync(_targetAuthorId!.Value);
        _submitResult = await _autoresPage.FillAndSubmitAsync(nuevoNombre, nuevoApellido);
    }

    [Then("el autor debe actualizarse correctamente en la base de datos con nombre {string} y apellido {string}")]
    public async Task ThenElAutorDebeActualizarseCorrectamente(string nombre, string apellido)
    {
        Assert.NotNull(_submitResult);
        Assert.True(_submitResult!.Accepted, _submitResult.ErrorMessage);
        Assert.True(await _autoresPage.IsAuthorVisibleInTableAsync(nombre.Trim(), apellido.Trim()));

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var updated = await db.Authors.FirstOrDefaultAsync(a => a.Id == _targetAuthorId);
        Assert.NotNull(updated);
        Assert.Equal(nombre.Trim(), updated!.FirstName);
        Assert.Equal(apellido.Trim(), updated.LastName);
    }

    [When("intento actualizar el autor con nombre {string} y apellido {string}")]
    public async Task WhenIntentoActualizarElAutor(string nuevoNombre, string nuevoApellido)
    {
        Assert.NotNull(_targetAuthorId);
        await EnsureAuthenticatedOnAuthorsPageAsync();
        await _autoresPage.OpenEditFormByIdAsync(_targetAuthorId!.Value);
        _submitResult = await _autoresPage.FillAndSubmitAsync(nuevoNombre, nuevoApellido);
    }

    [Then("el sistema debe rechazar la actualización del autor y mantener sus datos originales")]
    public async Task ThenElSistemaDebeRechazarLaActualizacion()
    {
        Assert.NotNull(_submitResult);
        Assert.False(_submitResult!.Accepted);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var current = await db.Authors.FirstOrDefaultAsync(a => a.Id == _targetAuthorId);
        Assert.NotNull(current);
        Assert.Equal(_originalFirstName, current!.FirstName);
        Assert.Equal(_originalLastName, current.LastName);
    }

    // -------------------------
    // DELETE & SELECT
    // -------------------------
    [When("elimino el autor de la base de datos")]
    public async Task WhenEliminoElAutor()
    {
        Assert.NotNull(_targetAuthorId);
        await EnsureAuthenticatedOnAuthorsPageAsync();
        await _autoresPage.DeleteByIdAsync(_targetAuthorId!.Value);
    }

    [Then("la eliminación del autor debe ser exitosa y el autor debe quedar inactivo")]
    public async Task ThenLaEliminacionDelAutorDebeSerExitosa()
    {
        Assert.NotNull(_targetAuthorId);
        Assert.False(await _autoresPage.IsAuthorIdVisibleInTableAsync(_targetAuthorId!.Value));

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var deleted = await db.Authors.FirstOrDefaultAsync(a => a.Id == _targetAuthorId);
        Assert.NotNull(deleted);
        Assert.False(deleted!.IsActive);
    }

    [Given("que existe al menos un autor activo registrado en la base de datos")]
    public async Task GivenQueExisteAlMenosUnAutorActivo()
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        if (!await db.Authors.AnyAsync(a => a.IsActive == true))
        {
            var author = new Author { FirstName = "AutorSelect", LastName = "UI", IsActive = true };
            db.Authors.Add(author);
            await db.SaveChangesAsync();
            _createdAuthorIds.Add(author.Id);
        }
    }

    [When("solicito el listado de todos los autores")]
    public async Task WhenSolicitoElListadoDeTodosLosAutores()
    {
        await EnsureAuthenticatedOnAuthorsPageAsync();
        _listedCount = await _autoresPage.GetListedAuthorsCountAsync();
    }

    [Then("el sistema debe devolver al menos un autor activo")]
    public void ThenElSistemaDebeDevolverAlMenosUnAutorActivo()
    {
        Assert.True(_listedCount > 0, "La tabla de autores en la UI no mostró ningún autor activo.");
    }

    // -------------------------
    // PAIRWISE (INSERT & UPDATE)
    // -------------------------
    [Given("que preparo los datos Pairwise de autor con nombre {string} y apellido {string}")]
    public void GivenQuePreparoLosDatosPairwiseDeAutor(string nombre, string apellido)
    {
        _firstName = ExpandPairwiseToken(nombre);
        _lastName = ExpandPairwiseToken(apellido);
    }

    [When("ejecuto el registro Pairwise del autor")]
    public async Task WhenEjecutoElRegistroPairwiseDelAutor()
    {
        await EnsureAuthenticatedOnAuthorsPageAsync();
        await _autoresPage.OpenCreateFormAsync();
        _submitResult = await _autoresPage.FillAndSubmitAsync(_firstName, _lastName);

        if (_submitResult.Accepted)
        {
            await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
            var created = await db.Authors
                .Where(a => a.FirstName == _firstName.Trim() && a.LastName == _lastName.Trim() && a.IsActive == true)
                .OrderByDescending(a => a.Id)
                .FirstOrDefaultAsync();
            if (created is not null)
                _createdAuthorIds.Add(created.Id);
        }
    }

    [Then("el registro Pairwise debe ser {string} con errores {string}")]
    public void ThenElRegistroPairwiseDebeSer(string resultado, string errores)
    {
        AssertPairwiseOutcome(resultado, errores);
    }

    [When("ejecuto la actualización Pairwise del autor")]
    public async Task WhenEjecutoLaActualizacionPairwiseDelAutor()
    {
        Assert.NotNull(_targetAuthorId);
        await EnsureAuthenticatedOnAuthorsPageAsync();
        await _autoresPage.OpenEditFormByIdAsync(_targetAuthorId!.Value);
        _submitResult = await _autoresPage.FillAndSubmitAsync(_firstName, _lastName);
    }

    [Then("la actualización Pairwise debe ser {string} con errores {string}")]
    public void ThenLaActualizacionPairwiseDebeSer(string resultado, string errores)
    {
        AssertPairwiseOutcome(resultado, errores);
    }

    private void AssertPairwiseOutcome(string resultado, string errores)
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
            Assert.False(string.IsNullOrWhiteSpace(_submitResult.ErrorMessage) && _submitResult.InvalidFields.Count == 0);
        }
    }

    private static string ExpandPairwiseToken(string token)
    {
        return token switch
        {
            "[vacio]" => string.Empty,
            "[null]" => string.Empty,
            "[espacio]" => "   ",
            "A*49" => new string('A', 49),
            "A*50" => new string('A', 50),
            "A*51" => new string('A', 51),
            _ => token.Replace("[espacio]", " ", StringComparison.Ordinal)
        };
    }
}
