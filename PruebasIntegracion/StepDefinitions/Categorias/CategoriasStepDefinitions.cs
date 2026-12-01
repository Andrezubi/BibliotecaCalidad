using Backend.Application.DTOs;
using Backend.Application.Services;
using Backend.Infraestructure.Repositories;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using PruebasIntegracion.Support;
using Xunit;

namespace PruebasIntegracion.StepDefinitions.Categorias;

[Binding]
public sealed class CategoriasStepDefinitions
{
    private readonly string _connectionString;
    private readonly List<byte> _createdCategoryIds = new();

    private CreateCategoryDto? _categoryDto;
    private Category? _categoryResult;
    private Category? _secondCategoryResult;
    private IEnumerable<Category>? _categoriesList;
    private bool _deleteResult;
    private Exception? _capturedException;
    private string _originalName = string.Empty;

    public CategoriasStepDefinitions()
    {
        var configuration = TestDatabaseHelper.BuildConfiguration();
        _connectionString = TestDatabaseHelper.GetConnectionString(configuration);
    }

    private CategoryService CreateService(LibraryDbcontext db)
    {
        return new CategoryService(new CategoryRepository(db));
    }

    // -------------------------
    // INSERT
    // -------------------------
    [Given("que se tienen los datos de una nueva categoría con nombre {string} y descripción {string}")]
    public void GivenQueSeTienenLosDatosDeUnaNuevaCategoria(string nombre, string descripcion)
    {
        _categoryDto = new CreateCategoryDto
        {
            Name = nombre,
            Description = descripcion
        };
    }

    [When("guardo la categoría en la base de datos")]
    public async Task WhenGuardoLaCategoriaEnLaBaseDeDatos()
    {
        Assert.NotNull(_categoryDto);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _categoryResult = await service.CreateAsync(_categoryDto!);
        _createdCategoryIds.Add(_categoryResult.Id);
    }

    [Then("el sistema debe devolver un Id de categoría válido")]
    public void ThenElSistemaDebeDevolverUnIdDeCategoriaValido()
    {
        Assert.NotNull(_categoryResult);
        Assert.True(_categoryResult!.Id > 0, "El Id de la categoría creada debe ser mayor a 0.");
    }

    [Then("la categoría con nombre {string} debe existir activa en la base de datos")]
    public async Task ThenLaCategoriaDebeExistirActivaEnLaBaseDeDatos(string nombre)
    {
        Assert.NotNull(_categoryResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        var categoryInDb = await service.GetByIdAsync(_categoryResult!.Id);
        Assert.NotNull(categoryInDb);
        Assert.Equal(nombre, categoryInDb!.Name);
        Assert.True(categoryInDb.IsActive);
    }

    [When("intento guardar la categoría en la base de datos")]
    public async Task WhenIntentoGuardarLaCategoriaEnLaBaseDeDatos()
    {
        Assert.NotNull(_categoryDto);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        try
        {
            _categoryResult = await service.CreateAsync(_categoryDto!);
            _createdCategoryIds.Add(_categoryResult.Id);
        }
        catch (Exception ex)
        {
            _capturedException = ex;
        }
    }

    [Then("el sistema debe rechazar el registro de la categoría por nombre obligatorio")]
    public void ThenElSistemaDebeRechazarElRegistroPorNombreObligatorio()
    {
        Assert.NotNull(_capturedException);
        Assert.IsType<ArgumentException>(_capturedException);
        Assert.Null(_categoryResult);
    }

    // -------------------------
    // UPDATE
    // -------------------------
    [Given("que existe una categoría activa registrada previamente")]
    public async Task GivenQueExisteUnaCategoriaActivaRegistradaPreviamente()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];
        _originalName = $"CatOrig_{suffix}";

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _categoryResult = await service.CreateAsync(new CreateCategoryDto
        {
            Name = _originalName,
            Description = "Descripción inicial de prueba"
        });
        _createdCategoryIds.Add(_categoryResult.Id);
    }

    [When("actualizo la categoría con nombre {string} y descripción {string}")]
    public async Task WhenActualizoLaCategoriaConNombreYDescripcion(string nuevoNombre, string nuevaDescripcion)
    {
        Assert.NotNull(_categoryResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _categoryResult = await service.UpdateAsync(_categoryResult!.Id, new CreateCategoryDto
        {
            Name = nuevoNombre,
            Description = nuevaDescripcion
        });
    }

    [Then("la categoría debe actualizarse correctamente en la base de datos con nombre {string} y descripción {string}")]
    public async Task ThenLaCategoriaDebeActualizarseCorrectamente(string nuevoNombre, string nuevaDescripcion)
    {
        Assert.NotNull(_categoryResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        var updated = await service.GetByIdAsync(_categoryResult!.Id);
        Assert.NotNull(updated);
        Assert.Equal(nuevoNombre, updated!.Name);
        Assert.Equal(nuevaDescripcion, updated.Description);
    }

    [Given("que existen dos categorías activas registradas previamente")]
    public async Task GivenQueExistenDosCategoriasActivasRegistradasPreviamente()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];
        _originalName = $"CatUno_{suffix}";

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _categoryResult = await service.CreateAsync(new CreateCategoryDto
        {
            Name = _originalName,
            Description = "Primera categoría"
        });
        _createdCategoryIds.Add(_categoryResult.Id);

        _secondCategoryResult = await service.CreateAsync(new CreateCategoryDto
        {
            Name = $"CatDos_{suffix}",
            Description = "Segunda categoría"
        });
        _createdCategoryIds.Add(_secondCategoryResult.Id);
    }

    [When("intento actualizar la primera categoría con el nombre de la segunda categoría")]
    public async Task WhenIntentoActualizarLaPrimeraCategoriaConNombreDuplicado()
    {
        Assert.NotNull(_categoryResult);
        Assert.NotNull(_secondCategoryResult);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        try
        {
            await service.UpdateAsync(_categoryResult!.Id, new CreateCategoryDto
            {
                Name = _secondCategoryResult!.Name,
                Description = "Intento duplicado"
            });
        }
        catch (Exception ex)
        {
            _capturedException = ex;
        }
    }

    [Then("el sistema debe rechazar la actualización de la categoría por nombre duplicado")]
    public async Task ThenElSistemaDebeRechazarLaActualizacionPorNombreDuplicado()
    {
        Assert.NotNull(_capturedException);
        Assert.IsType<InvalidOperationException>(_capturedException);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        var categoryInDb = await service.GetByIdAsync(_categoryResult!.Id);
        Assert.NotNull(categoryInDb);
        Assert.Equal(_originalName, categoryInDb!.Name);
    }

    // -------------------------
    // SELECT
    // -------------------------
    [Given("que existe al menos una categoría activa registrada en la base de datos")]
    public async Task GivenQueExisteAlMenosUnaCategoriaActivaRegistrada()
    {
        await GivenQueExisteUnaCategoriaActivaRegistradaPreviamente();
    }

    [When("solicito el listado de todas las categorías")]
    public async Task WhenSolicitoElListadoDeTodasLasCategorias()
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _categoriesList = await service.GetAllAsync();
    }

    [Then("el sistema debe devolver al menos una categoría activa")]
    public void ThenElSistemaDebeDevolverAlMenosUnaCategoriaActiva()
    {
        Assert.NotNull(_categoriesList);
        var list = _categoriesList!.ToList();
        Assert.NotEmpty(list);
        Assert.All(list, c => Assert.True(c.IsActive));
    }

    // -------------------------
    // DELETE
    // -------------------------
    [When("elimino la categoría de la base de datos")]
    public async Task WhenEliminoLaCategoriaDeLaBaseDeDatos()
    {
        Assert.NotNull(_categoryResult);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _deleteResult = await service.DeleteAsync(_categoryResult!.Id);
    }

    [Then("la eliminación de la categoría debe ser exitosa y la categoría debe quedar inactiva")]
    public async Task ThenLaEliminacionDeLaCategoriaDebeSerExitosa()
    {
        Assert.True(_deleteResult);
        Assert.NotNull(_categoryResult);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        var activeCategory = await service.GetByIdAsync(_categoryResult!.Id);
        Assert.Null(activeCategory);

        var rawCategory = await db.Categories.FirstOrDefaultAsync(c => c.Id == _categoryResult.Id);
        Assert.NotNull(rawCategory);
        Assert.False(rawCategory!.IsActive);
    }

    [AfterScenario]
    public async Task Cleanup()
    {
        if (_createdCategoryIds.Count == 0) return;

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var categories = await db.Categories
            .Where(c => _createdCategoryIds.Contains(c.Id))
            .ToListAsync();

        if (categories.Count > 0)
        {
            db.Categories.RemoveRange(categories);
            await db.SaveChangesAsync();
        }
    }
}
