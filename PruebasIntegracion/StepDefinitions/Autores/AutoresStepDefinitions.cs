using Backend.Application.DTOs;
using Backend.Application.Services;
using Backend.Domain.Validators;
using Backend.Infraestructure.Repositories;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using PruebasIntegracion.Support;
using Xunit;

namespace PruebasIntegracion.StepDefinitions.Autores;

[Binding]
public sealed class AutoresStepDefinitions
{
    private readonly string _connectionString;
    private readonly List<uint> _createdAuthorIds = new();

    private CreateAuthorDto? _authorDto;
    private Author? _authorResult;
    private IEnumerable<Author>? _authorsList;
    private bool _deleteResult;
    private Exception? _capturedException;
    private string _originalFirstName = string.Empty;
    private string _originalLastName = string.Empty;

    public AutoresStepDefinitions()
    {
        var configuration = TestDatabaseHelper.BuildConfiguration();
        _connectionString = TestDatabaseHelper.GetConnectionString(configuration);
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

    [AfterScenario]
    public async Task Cleanup()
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
}
