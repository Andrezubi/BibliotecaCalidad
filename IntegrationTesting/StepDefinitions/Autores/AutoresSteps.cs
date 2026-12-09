using Backend.Application.DTOs;
using Backend.Application.Services;
using Backend.Domain.Validators;
using Backend.Infraestructure.Repositories;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using IntegrationTesting.Support;
using Xunit;

namespace IntegrationTesting.StepDefinitions.Autores;

[Binding]
[Scope(Tag = "autores")]
public sealed class AutoresSteps
{
    // xUnit puede ejecutar Features distintas en paralelo. Evitar que Insert y
    // Update compitan por el mismo par de nombre/apellido en la BD de pruebas.
    private static readonly SemaphoreSlim AuthorScenarioGate = new(1, 1);
    private bool _gateAcquired;
    private int _pairCountBefore;
    private readonly string _connectionString;
    private readonly List<uint> _createdAuthorIds = new();

    private CreateAuthorDto? _authorDto;
    private Author? _authorResult;
    private IEnumerable<Author>? _authorsList;
    private bool _deleteResult;
    private Exception? _capturedException;
    private string _originalFirstName = string.Empty;
    private string _originalLastName = string.Empty;

    public AutoresSteps()
    {
        var configuration = TestDatabaseHelper.BuildConfiguration();
        _connectionString = TestDatabaseHelper.GetConnectionString(configuration);
        var database = new MySqlConnector.MySqlConnectionStringBuilder(_connectionString).Database;
        if (!string.Equals(database, "biblioteca_test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Las pruebas de autores requieren la base de datos biblioteca_test.");
    }

    private AuthorService CreateService(LibraryDbcontext db)
    {
        return new AuthorService(new AuthorRepository(db));
    }

    // -------------------------
    // INSERT
    // -------------------------
    [Given("que se tienen los datos de un nuevo autor con nombre {string} y apellido {string}")]
    public void GivenQueSeTienenLosDatosDeUnNuevoAutor(string nombre, string apellido)
    {
        _authorDto = new CreateAuthorDto
        {
            FirstName = nombre,
            LastName = apellido
        };
    }

    [When("guardo el autor en la base de datos")]
    public async Task WhenGuardoElAutorEnLaBaseDeDatos()
    {
        Assert.NotNull(_authorDto);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _authorResult = await service.CreateAsync(_authorDto!);
        _createdAuthorIds.Add(_authorResult.Id);
    }

    [Then("el sistema debe devolver un Id de autor válido")]
    public void ThenElSistemaDebeDevolverUnIdDeAutorValido()
    {
        Assert.NotNull(_authorResult);
        Assert.True(_authorResult!.Id > 0, "El Id del autor creado debe ser mayor a 0.");
    }

    [Then("el autor con nombre {string} y apellido {string} debe existir activo en la base de datos")]
    public async Task ThenElAutorDebeExistirActivoEnLaBaseDeDatos(string nombre, string apellido)
    {
        Assert.NotNull(_authorResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        var authorInDb = await service.GetByIdAsync(_authorResult!.Id);
        Assert.NotNull(authorInDb);
        Assert.Equal(nombre, authorInDb!.FirstName);
        Assert.Equal(apellido, authorInDb.LastName);
        Assert.True(authorInDb.IsActive);
    }

    [When("intento guardar el autor en la base de datos")]
    public async Task WhenIntentoGuardarElAutorEnLaBaseDeDatos()
    {
        Assert.NotNull(_authorDto);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        try
        {
            _authorResult = await service.CreateAsync(_authorDto!);
            _createdAuthorIds.Add(_authorResult.Id);
        }
        catch (Exception ex)
        {
            _capturedException = ex;
        }
    }

    [Then("el sistema debe rechazar el registro del autor por validación de datos")]
    public void ThenElSistemaDebeRechazarElRegistroDelAutorPorValidacionDeDatos()
    {
        Assert.NotNull(_capturedException);
        Assert.IsType<BookValidationException>(_capturedException);
        Assert.Null(_authorResult);
    }

    // -------------------------
    // UPDATE
    // -------------------------
    [Given("que existe un autor activo registrado previamente")]
    public async Task GivenQueExisteUnAutorActivoRegistradoPreviamente()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];
        _originalFirstName = $"AutorOrig_{suffix}";
        _originalLastName = $"ApellidoOrig_{suffix}";

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _authorResult = await service.CreateAsync(new CreateAuthorDto
        {
            FirstName = _originalFirstName,
            LastName = _originalLastName
        });
        _createdAuthorIds.Add(_authorResult.Id);
    }

    [When("actualizo el autor con nombre {string} y apellido {string}")]
    public async Task WhenActualizoElAutorConNombreYApellido(string nuevoNombre, string nuevoApellido)
    {
        Assert.NotNull(_authorResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _authorResult = await service.UpdateAsync(_authorResult!.Id, new CreateAuthorDto
        {
            FirstName = nuevoNombre,
            LastName = nuevoApellido
        });
    }

    [Then("el autor debe actualizarse correctamente en la base de datos con nombre {string} y apellido {string}")]
    public async Task ThenElAutorDebeActualizarseCorrectamente(string nuevoNombre, string nuevoApellido)
    {
        Assert.NotNull(_authorResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        var updated = await service.GetByIdAsync(_authorResult!.Id);
        Assert.NotNull(updated);
        Assert.Equal(nuevoNombre, updated!.FirstName);
        Assert.Equal(nuevoApellido, updated.LastName);
    }

    [When("intento actualizar el autor con nombre {string} y apellido {string}")]
    public async Task WhenIntentoActualizarElAutorConNombreYApellido(string nuevoNombre, string nuevoApellido)
    {
        Assert.NotNull(_authorResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        try
        {
            await service.UpdateAsync(_authorResult!.Id, new CreateAuthorDto
            {
                FirstName = nuevoNombre,
                LastName = nuevoApellido
            });
        }
        catch (Exception ex)
        {
            _capturedException = ex;
        }
    }

    [Then("el sistema debe rechazar la actualización del autor y mantener sus datos originales")]
    public async Task ThenElSistemaDebeRechazarLaActualizacionDelAutor()
    {
        Assert.NotNull(_capturedException);
        Assert.IsType<BookValidationException>(_capturedException);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        var authorInDb = await service.GetByIdAsync(_authorResult!.Id);
        Assert.NotNull(authorInDb);
        Assert.Equal(_originalFirstName, authorInDb!.FirstName);
        Assert.Equal(_originalLastName, authorInDb.LastName);
    }

    // -------------------------
    // SELECT
    // -------------------------
    [Given("que existe al menos un autor activo registrado en la base de datos")]
    public async Task GivenQueExisteAlMenosUnAutorActivoRegistrado()
    {
        await GivenQueExisteUnAutorActivoRegistradoPreviamente();
    }

    [When("solicito el listado de todos los autores")]
    public async Task WhenSolicitoElListadoDeTodosLosAutores()
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _authorsList = await service.GetAllAsync();
    }

    [Then("el sistema debe devolver al menos un autor activo")]
    public void ThenElSistemaDebeDevolverAlMenosUnAutorActivo()
    {
        Assert.NotNull(_authorsList);
        var list = _authorsList!.ToList();
        Assert.NotEmpty(list);
        Assert.NotNull(_authorResult);
        Assert.Contains(list, a => a.Id == _authorResult!.Id);
        Assert.All(list, a => Assert.True(a.IsActive));
    }

    // -------------------------
    // DELETE
    // -------------------------
    [When("elimino el autor de la base de datos")]
    public async Task WhenEliminoElAutorDeLaBaseDeDatos()
    {
        Assert.NotNull(_authorResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _deleteResult = await service.DeleteAsync(_authorResult!.Id);
    }

    [Then("la eliminación del autor debe ser exitosa y el autor debe quedar inactivo")]
    public async Task ThenLaEliminacionDelAutorDebeSerExitosa()
    {
        Assert.True(_deleteResult);
        Assert.NotNull(_authorResult);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        var activeAuthor = await service.GetByIdAsync(_authorResult!.Id);
        Assert.Null(activeAuthor);

        var rawAuthor = await db.Authors.FirstOrDefaultAsync(a => a.Id == _authorResult.Id);
        Assert.NotNull(rawAuthor);
        Assert.False(rawAuthor!.IsActive);
    }

    // -------------------------
    // PAIRWISE: INSERT + UPDATE
    // -------------------------
    [BeforeScenario("autores")]
    public async Task SerializeAuthorScenarioAsync()
    {
        await AuthorScenarioGate.WaitAsync();
        _gateAcquired = true;
    }

    // Los tokens evitan que Gherkin recorte espacios en las celdas Examples.
    // null se pasa realmente al servicio, no como la cadena "null".
    private static string? DecodePairwiseValue(string value) => value switch
    {
        "[null]" => null,
        "[vacio]" => string.Empty,
        "A*49" => new string('A', 49),
        "A*50" => new string('A', 50),
        "A*51" => new string('A', 51),
        _ => value.Replace("[espacio]", " ", StringComparison.Ordinal)
    };

    [Given("que preparo los datos Pairwise de autor con nombre {string} y apellido {string}")]
    public void GivenPairwiseData(string nombre, string apellido)
    {
        _authorDto = new CreateAuthorDto
        {
            // El null es intencional para comprobar entradas inválidas en el servicio.
            FirstName = DecodePairwiseValue(nombre)!,
            LastName = DecodePairwiseValue(apellido)!
        };
    }

    private (string FirstName, string LastName) ExpectedPair()
    {
        Assert.NotNull(_authorDto);
        return (_authorDto!.FirstName?.Trim() ?? string.Empty,
                _authorDto.LastName?.Trim() ?? string.Empty);
    }

    private async Task<int> CountPairAsync(LibraryDbcontext db)
    {
        var (first, last) = ExpectedPair();
        return await db.Authors.AsNoTracking().CountAsync(a =>
            a.FirstName == first && a.LastName == last);
    }

    private async Task AssertNoActiveDuplicateAsync(LibraryDbcontext db, uint? excludeId = null)
    {
        var (first, last) = ExpectedPair();
        // Solo es una precondición para pares que podrían ser válidos.
        // No borrar ni modificar datos existentes para forzar una prueba a pasar.
        if (first.Length is < 1 or > 50 || last.Length is < 1 or > 50)
            return;

        var query = db.Authors.AsNoTracking().Where(a =>
            a.IsActive == true && a.FirstName == first && a.LastName == last);
        if (excludeId is uint id)
            query = query.Where(a => a.Id != id);
        var exists = await query.AnyAsync();
        Assert.False(exists,
            $"Ya existe un autor activo con el par '{first}' / '{last}' en biblioteca_test. " +
            "Usa una base de pruebas sin esos datos preexistentes.");
    }

    [When("ejecuto el registro Pairwise del autor")]
    public async Task WhenPairwiseInsert()
    {
        Assert.NotNull(_authorDto);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        await AssertNoActiveDuplicateAsync(db);
        _pairCountBefore = await CountPairAsync(db);
        var service = CreateService(db);
        try
        {
            _authorResult = await service.CreateAsync(_authorDto!);
            _createdAuthorIds.Add(_authorResult.Id);
        }
        catch (BookValidationException ex)
        {
            _capturedException = ex;
        }
    }

    private void AssertPairwiseValidation(string errores)
    {
        var ex = Assert.IsType<BookValidationException>(_capturedException);
        var expected = errores.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .OrderBy(x => x, StringComparer.Ordinal).ToArray();
        var actual = ex.Errors.Keys.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(expected, actual);
        Assert.All(ex.Errors.Values, messages => Assert.NotEmpty(messages));
    }

    [Then("el registro Pairwise debe ser {string} con errores {string}")]
    public async Task ThenPairwiseInsert(string resultado, string errores)
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        if (resultado == "Aceptado")
        {
            Assert.Equal("ninguno", errores);
            Assert.Null(_capturedException);
            Assert.NotNull(_authorResult);
            Assert.True(_authorResult!.Id > 0);
            var stored = await db.Authors.AsNoTracking()
                .SingleOrDefaultAsync(a => a.Id == _authorResult.Id);
            Assert.NotNull(stored);
            var (first, last) = ExpectedPair();
            Assert.Equal(first, stored!.FirstName);
            Assert.Equal(last, stored.LastName);
            Assert.True(stored.IsActive);
            Assert.Equal(_pairCountBefore + 1, await CountPairAsync(db));
        }
        else
        {
            Assert.Equal("Rechazado", resultado);
            AssertPairwiseValidation(errores);
            Assert.Null(_authorResult);
            Assert.Equal(_pairCountBefore, await CountPairAsync(db));
        }
    }

    [When("ejecuto la actualización Pairwise del autor")]
    public async Task WhenPairwiseUpdate()
    {
        Assert.NotNull(_authorDto);
        Assert.NotNull(_authorResult);
        var id = _authorResult!.Id;
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        await AssertNoActiveDuplicateAsync(db, id);
        var service = CreateService(db);
        try
        {
            var updated = await service.UpdateAsync(id, _authorDto!);
            Assert.NotNull(updated);
            Assert.Equal(id, updated!.Id);
            _authorResult = updated;
        }
        catch (BookValidationException ex)
        {
            _capturedException = ex;
        }
    }

    [Then("la actualización Pairwise debe ser {string} con errores {string}")]
    public async Task ThenPairwiseUpdate(string resultado, string errores)
    {
        Assert.NotNull(_authorResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var stored = await db.Authors.AsNoTracking()
            .SingleOrDefaultAsync(a => a.Id == _authorResult!.Id);
        Assert.NotNull(stored);
        Assert.True(stored!.IsActive);
        if (resultado == "Aceptado")
        {
            Assert.Equal("ninguno", errores);
            Assert.Null(_capturedException);
            var (first, last) = ExpectedPair();
            Assert.Equal(first, stored.FirstName);
            Assert.Equal(last, stored.LastName);
        }
        else
        {
            Assert.Equal("Rechazado", resultado);
            AssertPairwiseValidation(errores);
            Assert.Equal(_originalFirstName, stored.FirstName);
            Assert.Equal(_originalLastName, stored.LastName);
        }
    }

    [AfterScenario("autores")]
    public async Task Cleanup()
    {
        try
        {
            if (_createdAuthorIds.Count == 0) return;

            await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
            var authors = await db.Authors
                .Where(a => _createdAuthorIds.Contains(a.Id))
                .ToListAsync();

            if (authors.Count > 0)
            {
                db.Authors.RemoveRange(authors);
                await db.SaveChangesAsync();
            }
        }
        finally
        {
            if (_gateAcquired)
            {
                _gateAcquired = false;
                AuthorScenarioGate.Release();
            }
        }
    }
}
