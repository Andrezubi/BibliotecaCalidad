using Backend.Application.DTOs;
using Backend.Application.Services;
using Backend.Domain.Validators;
using Backend.Infraestructure.Repositories;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using PruebasIntegracion.Support;
using Xunit;

namespace PruebasIntegracion.StepDefinitions.Categorias;

[Binding]
[Scope(Tag = "categorias")]
public sealed class CategoriasStepDefinitions
{
    // xUnit puede ejecutar Features distintas en paralelo; serializar escenarios de categorías
    // para evitar colisiones sobre UQ_Category_Name y el límite TINYINT UNSIGNED de Id.
    private static readonly SemaphoreSlim CategoryScenarioGate = new(1, 1);
    private bool _gateAcquired;
    private int _countBefore;
    private readonly string _connectionString;
    private readonly List<byte> _createdCategoryIds = new();

    private CreateCategoryDto? _categoryDto;
    private Category? _categoryResult;
    private Category? _secondCategoryResult;
    private IEnumerable<Category>? _categoriesList;
    private bool _deleteResult;
    private Exception? _capturedException;
    private string _originalName = string.Empty;
    private string? _originalDescription;
    private string _expectedName = string.Empty;
    private string? _expectedDescription;

    public CategoriasStepDefinitions()
    {
        var configuration = TestDatabaseHelper.BuildConfiguration();
        _connectionString = TestDatabaseHelper.GetConnectionString(configuration);
        var database = new MySqlConnector.MySqlConnectionStringBuilder(_connectionString).Database;
        if (!string.Equals(database, "biblioteca_test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Las pruebas de categorías requieren la base de datos biblioteca_test.");
    }

    private CategoryService CreateService(LibraryDbcontext db)
    {
        return new CategoryService(new CategoryRepository(db));
    }

    [BeforeScenario("categorias")]
    public async Task SerializeCategoryScenarioAsync()
    {
        await CategoryScenarioGate.WaitAsync();
        _gateAcquired = true;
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
        _originalDescription = "Descripción inicial de prueba";

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        _categoryResult = await service.CreateAsync(new CreateCategoryDto
        {
            Name = _originalName,
            Description = _originalDescription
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

    // -------------------------
    // PAIRWISE: INSERT + UPDATE
    // -------------------------
    private static string? DecodePairwiseDescription(string value) => value switch
    {
        "null" or "[null]" => null,
        "Vacío" or "[vacio]" => string.Empty,
        "A×499" or "A*499" => new string('A', 499),
        "A×500" or "A*500" => new string('A', 500),
        "A×501" or "A*501" => new string('A', 501),
        _ => value
    };

    private static async Task<string> ResolvePairwiseNameAsync(LibraryDbcontext db, string token)
    {
        if (token is "Vacío" or "[vacio]")
            return string.Empty;

        if (token is "A×51" or "A*51")
            return new string('A', 51);

        var existingNames = await db.Categories
            .AsNoTracking()
            .Select(c => c.Name)
            .ToListAsync();
        var used = new HashSet<string>(existingNames, StringComparer.OrdinalIgnoreCase);

        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        if (token == "A")
        {
            foreach (var ch in alphabet)
            {
                var candidate = ch.ToString();
                if (!used.Contains(candidate))
                    return candidate;
            }
            throw new InvalidOperationException("No hay un nombre único de 1 carácter disponible en la tabla category.");
        }

        if (token == "AB")
        {
            if (!used.Contains("AB"))
                return "AB";

            foreach (var first in alphabet)
            {
                foreach (var second in alphabet)
                {
                    var candidate = string.Concat(first, second);
                    if (!used.Contains(candidate))
                        return candidate;
                }
            }
            throw new InvalidOperationException("No hay un nombre único de 2 caracteres disponible en la tabla category.");
        }

        if (token is "A×49" or "A*49")
        {
            return $"C{Guid.NewGuid():N}{new string('A', 16)}";
        }

        if (token is "A×50" or "A*50")
        {
            return $"C{Guid.NewGuid():N}{new string('A', 17)}";
        }

        return token;
    }

    [Given("que preparo los datos Pairwise de categoría con nombre {string} y descripción {string}")]
    public async Task GivenQuePreparoLosDatosPairwiseDeCategoria(string nombre, string descripcion)
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var resolvedName = await ResolvePairwiseNameAsync(db, nombre);
        var decodedDescription = DecodePairwiseDescription(descripcion);

        _categoryDto = new CreateCategoryDto
        {
            Name = resolvedName,
            Description = decodedDescription
        };
        _expectedName = resolvedName.Trim();
        _expectedDescription = string.IsNullOrWhiteSpace(decodedDescription)
            ? null
            : decodedDescription.Trim();
    }

    [When("ejecuto el registro Pairwise de la categoría")]
    public async Task WhenEjecutoElRegistroPairwiseDeLaCategoria()
    {
        Assert.NotNull(_categoryDto);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        _countBefore = await db.Categories.AsNoTracking().CountAsync();
        var service = CreateService(db);

        try
        {
            _categoryResult = await service.CreateAsync(_categoryDto!);
            _createdCategoryIds.Add(_categoryResult.Id);
        }
        catch (Exception ex) when (ex is ArgumentException or DbUpdateException or BookValidationException or InvalidOperationException)
        {
            _capturedException = ex;
        }
    }

    [Then("el registro Pairwise de la categoría debe ser {string}")]
    public async Task ThenElRegistroPairwiseDeLaCategoriaDebeSer(string resultado)
    {
        Assert.NotNull(_categoryDto);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);

        if (resultado == "Aceptado")
        {
            Assert.Null(_capturedException);
            Assert.NotNull(_categoryResult);
            Assert.True(_categoryResult!.Id > 0, "El Id de la categoría creada debe ser mayor a 0.");

            var stored = await db.Categories.AsNoTracking()
                .SingleOrDefaultAsync(c => c.Id == _categoryResult.Id);
            Assert.NotNull(stored);
            Assert.Equal(_expectedName, stored!.Name);
            Assert.Equal(_expectedDescription, stored.Description);
            Assert.True(stored.IsActive);
            Assert.Equal(_countBefore + 1, await db.Categories.AsNoTracking().CountAsync());
        }
        else
        {
            Assert.Equal("Rechazado", resultado);
            AssertRejectionException();
            Assert.Null(_categoryResult);
            Assert.Equal(_countBefore, await db.Categories.AsNoTracking().CountAsync());
        }
    }

    [When("ejecuto la actualización Pairwise de la categoría")]
    public async Task WhenEjecutoLaActualizacionPairwiseDeLaCategoria()
    {
        Assert.NotNull(_categoryDto);
        Assert.NotNull(_categoryResult);
        var id = _categoryResult!.Id;

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var service = CreateService(db);

        try
        {
            var updated = await service.UpdateAsync(id, _categoryDto!);
            Assert.NotNull(updated);
            Assert.Equal(id, updated!.Id);
            _categoryResult = updated;
        }
        catch (Exception ex) when (ex is ArgumentException or DbUpdateException or BookValidationException or InvalidOperationException)
        {
            _capturedException = ex;
        }
    }

    [Then("la actualización Pairwise de la categoría debe ser {string}")]
    public async Task ThenLaActualizacionPairwiseDeLaCategoriaDebeSer(string resultado)
    {
        Assert.NotNull(_categoryDto);
        Assert.NotNull(_categoryResult);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var stored = await db.Categories.AsNoTracking()
            .SingleOrDefaultAsync(c => c.Id == _categoryResult!.Id);
        Assert.NotNull(stored);
        Assert.True(stored!.IsActive);

        if (resultado == "Aceptado")
        {
            Assert.Null(_capturedException);
            Assert.Equal(_expectedName, stored.Name);
            Assert.Equal(_expectedDescription, stored.Description);
        }
        else
        {
            Assert.Equal("Rechazado", resultado);
            AssertRejectionException();
            Assert.Equal(_originalName, stored.Name);
            Assert.Equal(_originalDescription, stored.Description);
        }
    }

    private void AssertRejectionException()
    {
        Assert.NotNull(_capturedException);
        Assert.NotNull(_categoryDto);

        if (string.IsNullOrWhiteSpace(_categoryDto!.Name))
        {
            Assert.IsType<ArgumentException>(_capturedException);
            return;
        }

        Assert.True(
            _capturedException is DbUpdateException or BookValidationException,
            $"Se esperaba rechazo por longitud inválida (DbUpdateException/BookValidationException), pero se obtuvo {_capturedException!.GetType().Name}: {_capturedException.Message}");
    }

    [AfterScenario("categorias")]
    public async Task Cleanup()
    {
        try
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

            // Category.Id es TINYINT UNSIGNED (máx. 255); reajustar AUTO_INCREMENT a MAX(Id)+1 tras limpiar.
            await db.Database.ExecuteSqlRawAsync("ALTER TABLE category AUTO_INCREMENT = 1;");
        }
        finally
        {
            if (_gateAcquired)
            {
                _gateAcquired = false;
                CategoryScenarioGate.Release();
            }
        }
    }
}
