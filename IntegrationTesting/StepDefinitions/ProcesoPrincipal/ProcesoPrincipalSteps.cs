using Backend.Application.DTOs;
using Backend.Application.Services;
using Backend.Infraestructure.Repositories;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using IntegrationTesting.Support;
using Xunit;

namespace IntegrationTesting.StepDefinitions;

[Binding]
public sealed class ProcesoPrincipalSteps
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    private User? _borrower;
    private User? _librarian;
    private readonly List<Book> _books = new();
    private readonly List<Copy> _copies = new();
    private int? _loanId;
    private readonly List<ReturnResultDto> _returnResults = new();

    public ProcesoPrincipalSteps()
    {
        _configuration = TestDatabaseHelper.BuildConfiguration();
        _connectionString = TestDatabaseHelper.GetConnectionString(_configuration);
    }

    [Given("que existe un lector activo sin préstamos pendientes")]
    public async Task GivenQueExisteUnLectorActivoSinPrestamosPendientes()
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);

        var suffix = Guid.NewGuid().ToString("N")[..8];
        var ciBase = Random.Shared.Next(50_000_000, 99_999_998);

        _librarian = new User
        {
            Ci = ciBase,
            FirstName = "Biblio",
            LastName = "Prueba",
            Username = $"lib_{suffix}",
            PasswordHash = "AQAAAAIAAYagAAAAEJyjbHgfdc1gvuf7MhSKY2Kgdr9WdLycLe+br7wq0PwKqGgnCKyxBWfBihsnOcWrCA==",
            Role = "Librarian",
            IsLibraryComputerUser = false,
            Status = "Active",
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        _borrower = new User
        {
            Ci = ciBase + 1,
            FirstName = "Lector",
            LastName = "Prueba",
            Username = $"lec_{suffix}",
            PasswordHash = "AQAAAAIAAYagAAAAEJyjbHgfdc1gvuf7MhSKY2Kgdr9WdLycLe+br7wq0PwKqGgnCKyxBWfBihsnOcWrCA==",
            Role = "User",
            IsLibraryComputerUser = false,
            Status = "Active",
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        db.Users.AddRange(_librarian, _borrower);
        await db.SaveChangesAsync();

        var loanRepo = new LoanRepository(db);
        var hasPending = await loanRepo.HasPendingLoanAsync(_borrower.Id);
        Assert.False(hasPending, "El lector de prueba no debe tener préstamos pendientes.");
    }

    [Given("existen {int} libros con al menos una copia disponible cada uno")]
    public async Task GivenExistenLibrosConAlMenosUnaCopiaDisponibleCadaUno(int cantidadLibros)
    {
        Assert.InRange(cantidadLibros, 1, 2);
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);

        // Asegurar que existan los estados base de copia (1 = Disponible, 2 = Prestado)
        if (!await db.Copystatuses.AnyAsync(s => s.Id == 1))
        {
            db.Copystatuses.Add(new Copystatus { Id = 1, Name = "Disponible" });
        }
        if (!await db.Copystatuses.AnyAsync(s => s.Id == 2))
        {
            db.Copystatuses.Add(new Copystatus { Id = 2, Name = "Prestado" });
        }
        await db.SaveChangesAsync();

        for (var i = 1; i <= cantidadLibros; i++)
        {
            var suffix = Guid.NewGuid().ToString("N")[..6];
            var book = new Book
            {
                Title = $"Libro Prueba Integración {i} {suffix}",
                EditionNumber = 1,
                Isbn = $"978{Random.Shared.Next(100000000, 999999999)}0",
                PublicationYear = 2024,
                PageCount = 200,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            db.Books.Add(book);
            await db.SaveChangesAsync();
            _books.Add(book);

            var copy = new Copy
            {
                BookId = book.Id,
                InternalCode = $"CP-{suffix}-{i}",
                StatusId = 1,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            db.Copies.Add(copy);
            await db.SaveChangesAsync();
            _copies.Add(copy);
        }
    }
    [Given("existe 1 libro con al menos una copia disponible")]
    public async Task GivenExisteUnLibroConAlMenosUnaCopiaDisponible()
    {
        await GivenExistenLibrosConAlMenosUnaCopiaDisponibleCadaUno(1);
    }

    [When("registro un préstamo para el lector con los {int} libros")]
    public async Task WhenRegistroUnPrestamoParaElLectorConLosLibros(int cantidadLibros)
    {
        Assert.NotNull(_borrower);
        Assert.NotNull(_librarian);
        Assert.Equal(cantidadLibros, _books.Count);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var loanRepo = new LoanRepository(db);
        var loanService = new LoanService(loanRepo, _configuration);

        var bookIds = _books.Select(b => b.Id).ToList();
        var (success, error, loanId) = await loanService.RegisterLoanAsync(
            _borrower!.Id,
            bookIds,
            _librarian!.Id);

        Assert.True(success, $"El préstamo debió registrarse sin errores. Error: {error}");
        Assert.NotNull(loanId);
        _loanId = loanId;
    }
    [When("registro un préstamo para el lector con 1 libro")]
    public async Task WhenRegistroUnPrestamoParaElLectorConUnLibro()
    {
        await WhenRegistroUnPrestamoParaElLectorConLosLibros(1);
    }

    [Then("el préstamo debe crearse correctamente y las copias deben quedar en estado prestado")]
    public async Task ThenElPrestamoDebeCrearseCorrectamenteYLasCopiasDebenQuedarEnEstadoPrestado()
    {
        Assert.NotNull(_loanId);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var loan = await db.Loans
            .Include(l => l.Loanitems)
            .FirstOrDefaultAsync(l => l.Id == (uint)_loanId!.Value);

        Assert.NotNull(loan);
        Assert.Equal("Active", loan!.Status);
        Assert.Equal(_books.Count, loan.Loanitems.Count);

        foreach (var copy in _copies)
        {
            var copyInDb = await db.Copies.FirstOrDefaultAsync(c => c.Id == copy.Id);
            Assert.NotNull(copyInDb);
            Assert.Equal((byte)2, copyInDb!.StatusId);
        }
    }

    [When("se registra la devolución de los libros con días de atraso")]
    public async Task WhenSeRegistraLaDevolucionDeLosLibrosConDiasDeAtraso()
    {
        Assert.NotNull(_loanId);

        // Simular que la fecha límite venció hace 7 días para garantizar días hábiles de atraso
        await using (var dbUpdate = TestDatabaseHelper.CreateDbContext(_connectionString))
        {
            var loan = await dbUpdate.Loans.FirstOrDefaultAsync(l => l.Id == (uint)_loanId!.Value);
            Assert.NotNull(loan);
            loan!.DueDate = DateTime.Now.AddDays(-7);
            await dbUpdate.SaveChangesAsync();
        }

        foreach (var copy in _copies)
        {
            await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
            var loanRepo = new LoanRepository(db);
            var loanService = new LoanService(loanRepo, _configuration);

            var result = await loanService.RegisterReturnAsync(copy.Id, confirm: true);
            Assert.NotNull(result);
            _returnResults.Add(result!);
        }
    }

    [Then("las copias deben volver a estar disponibles, el préstamo debe completarse y se debe generar la multa correspondiente")]
    public async Task ThenLasCopiasDebenVolverAEstarDisponiblesElPrestamoDebeCompletarseYSeDebeGenerarLaMulta()
    {
        Assert.NotNull(_loanId);
        Assert.Equal(_copies.Count, _returnResults.Count);

        foreach (var result in _returnResults)
        {
            Assert.True(result.HasFine, "La devolución atrasada debe generar una multa.");
            Assert.True(result.OverdueDays > 0, "Los días de atraso deben ser mayores a 0.");
            Assert.True(result.Amount > 0, "El monto de la multa debe ser mayor a 0.");
        }

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);

        foreach (var copy in _copies)
        {
            var copyInDb = await db.Copies.FirstOrDefaultAsync(c => c.Id == copy.Id);
            Assert.NotNull(copyInDb);
            Assert.Equal((byte)1, copyInDb!.StatusId);
        }

        var loan = await db.Loans
            .Include(l => l.Loanitems)
            .FirstOrDefaultAsync(l => l.Id == (uint)_loanId!.Value);
        Assert.NotNull(loan);
        Assert.Equal("Completed", loan!.Status);
        Assert.All(loan.Loanitems, item => Assert.Equal("Returned", item.Status));

        var fines = await db.Fines.Where(f => f.LoanId == (uint)_loanId!.Value).ToListAsync();
        Assert.Equal(_copies.Count, fines.Count);
        Assert.All(fines, fine =>
        {
            Assert.Equal("Pending", fine.Status);
            Assert.True(fine.Amount > 0);
        });
    }

    [Then("las copias deben volver a estar disponibles y el préstamo debe completarse sin generar multas")]
    public async Task ThenLasCopiasDebenVolverAEstarDisponiblesYElPrestamoDebeCompletarseSinMultas()
    {
        Assert.NotNull(_loanId);
        Assert.Equal(_copies.Count, _returnResults.Count);

        // Verificar que no se generen multas
        foreach (var result in _returnResults)
        {
            Assert.False(
                result.HasFine,
                "La devolución dentro del plazo no debe generar multas.");

            Assert.Equal(0, result.OverdueDays);
            Assert.Equal(0m, result.Amount);
        }

        await using var db =
            TestDatabaseHelper.CreateDbContext(_connectionString);

        // Verificar que las copias vuelvan a estar disponibles
        foreach (var copy in _copies)
        {
            var copyInDb = await db.Copies
                .FirstOrDefaultAsync(c => c.Id == copy.Id);

            Assert.NotNull(copyInDb);
            Assert.Equal((byte)1, copyInDb!.StatusId);
        }

        // Verificar que el préstamo esté completado
        var loan = await db.Loans
            .Include(l => l.Loanitems)
            .FirstOrDefaultAsync(l => l.Id == (uint)_loanId!.Value);

        Assert.NotNull(loan);
        Assert.Equal("Completed", loan!.Status);
        Assert.Equal(_copies.Count, loan.Loanitems.Count);

        Assert.All(
            loan.Loanitems,
            item => Assert.Equal("Returned", item.Status));

        // Verificar que no existan multas asociadas
        var fines = await db.Fines
            .Where(f => f.LoanId == (uint)_loanId!.Value)
            .ToListAsync();

        Assert.Empty(fines);
    }

    [When("se registra la devolución de los libros dentro del plazo")]
    public async Task WhenSeRegistraLaDevolucionDeLosLibrosDentroDelPlazo()
    {
        Assert.NotNull(_loanId);

        await using (var dbCheck =
            TestDatabaseHelper.CreateDbContext(_connectionString))
        {
            var loan = await dbCheck.Loans
                .FirstOrDefaultAsync(l => l.Id == (uint)_loanId!.Value);

            Assert.NotNull(loan);

            Assert.True(
                loan!.DueDate >= DateTime.Now,
                "El préstamo debe encontrarse dentro del plazo de devolución.");
        }

        foreach (var copy in _copies)
        {
            await using var db =
                TestDatabaseHelper.CreateDbContext(_connectionString);

            var loanRepo = new LoanRepository(db);
            var loanService = new LoanService(loanRepo, _configuration);

            var result = await loanService.RegisterReturnAsync(
                copy.Id,
                confirm: true);

            Assert.NotNull(result);
            _returnResults.Add(result!);
        }
    }

    [AfterScenario]
    public async Task Cleanup()
    {
        if (_loanId == null && _copies.Count == 0 && _books.Count == 0 && _borrower == null && _librarian == null)
        {
            return;
        }

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);

        if (_loanId != null)
        {
            var loanId = (uint)_loanId.Value;
            var fines = await db.Fines.Where(f => f.LoanId == loanId).ToListAsync();
            if (fines.Count > 0)
            {
                db.Fines.RemoveRange(fines);
                await db.SaveChangesAsync();
            }

            var items = await db.Loanitems.Where(li => li.LoanId == loanId).ToListAsync();
            if (items.Count > 0)
            {
                db.Loanitems.RemoveRange(items);
                await db.SaveChangesAsync();
            }

            var loan = await db.Loans.FirstOrDefaultAsync(l => l.Id == loanId);
            if (loan != null)
            {
                db.Loans.Remove(loan);
                await db.SaveChangesAsync();
            }
        }

        if (_copies.Count > 0)
        {
            var copyIds = _copies.Select(c => c.Id).ToList();
            var copies = await db.Copies.Where(c => copyIds.Contains(c.Id)).ToListAsync();
            if (copies.Count > 0)
            {
                db.Copies.RemoveRange(copies);
                await db.SaveChangesAsync();
            }
        }

        if (_books.Count > 0)
        {
            var bookIds = _books.Select(b => b.Id).ToList();
            var books = await db.Books.Where(b => bookIds.Contains(b.Id)).ToListAsync();
            if (books.Count > 0)
            {
                db.Books.RemoveRange(books);
                await db.SaveChangesAsync();
            }
        }

        var userIds = new List<ushort>();
        if (_borrower != null) userIds.Add(_borrower.Id);
        if (_librarian != null) userIds.Add(_librarian.Id);

        if (userIds.Count > 0)
        {
            var users = await db.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();
            if (users.Count > 0)
            {
                db.Users.RemoveRange(users);
                await db.SaveChangesAsync();
            }
        }
    }
}
