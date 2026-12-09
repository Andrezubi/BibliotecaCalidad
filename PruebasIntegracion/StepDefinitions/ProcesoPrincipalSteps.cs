using Backend.Infraestructure.Repositories;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using PruebasIntegracion.Pages.Common;
using PruebasIntegracion.Pages.ProcesoPrincipal;
using PruebasIntegracion.Support;
using Xunit;

namespace PruebasIntegracion.StepDefinitions;

[Binding]
[Scope(Tag = "proceso_principal")]
public sealed class ProcesoPrincipalSteps
{
    private readonly string _connectionString;
    private readonly IPage _page;
    private readonly LoginPage _loginPage;
    private readonly LoanPage _loanPage;
    private readonly LoanDetailsPage _loanDetailsPage;

    private User? _borrower;
    private User? _librarian;
    private readonly List<Book> _books = new();
    private readonly List<Copy> _copies = new();
    private uint? _loanId;

    public ProcesoPrincipalSteps(IPage page)
    {
        _page = page;
        _loginPage = new LoginPage(page);
        _loanPage = new LoanPage(page);
        _loanDetailsPage = new LoanDetailsPage(page);

        var configuration = TestDatabaseHelper.BuildConfiguration();
        _connectionString = TestDatabaseHelper.GetConnectionString(configuration);
        var database = new MySqlConnector.MySqlConnectionStringBuilder(_connectionString).Database;
        if (!string.Equals(database, "biblioteca_test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Las pruebas del proceso principal requieren la base de datos biblioteca_test.");
    }

    [AfterScenario("proceso_principal")]
    public async Task CleanupAsync()
    {
        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);

        if (_loanId.HasValue)
        {
            var fines = await db.Fines.Where(f => f.LoanId == _loanId.Value).ToListAsync();
            if (fines.Count > 0) db.Fines.RemoveRange(fines);

            var loanItems = await db.Loanitems.Where(li => li.LoanId == _loanId.Value).ToListAsync();
            if (loanItems.Count > 0) db.Loanitems.RemoveRange(loanItems);

            var loan = await db.Loans.FirstOrDefaultAsync(l => l.Id == _loanId.Value);
            if (loan is not null) db.Loans.Remove(loan);
        }

        if (_copies.Count > 0)
        {
            var copyIds = _copies.Select(c => c.Id).ToList();
            var copies = await db.Copies.Where(c => copyIds.Contains(c.Id)).ToListAsync();
            if (copies.Count > 0) db.Copies.RemoveRange(copies);
        }

        if (_books.Count > 0)
        {
            var bookIds = _books.Select(b => b.Id).ToList();
            var books = await db.Books.Where(b => bookIds.Contains(b.Id)).ToListAsync();
            if (books.Count > 0) db.Books.RemoveRange(books);
        }

        if (_borrower is not null)
        {
            var borrower = await db.Users.FirstOrDefaultAsync(u => u.Id == _borrower.Id);
            if (borrower is not null) db.Users.Remove(borrower);
        }

        if (_librarian is not null)
        {
            var librarian = await db.Users.FirstOrDefaultAsync(u => u.Id == _librarian.Id);
            if (librarian is not null) db.Users.Remove(librarian);
        }

        await db.SaveChangesAsync();
    }

    [Given("que existe un lector activo sin préstamos pendientes")]
    public async Task GivenQueExisteUnLectorActivoSinPrestamosPendientes()
    {
        _librarian = await TestDatabaseHelper.CreateTempLibrarianAsync(_connectionString);

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        if (!await db.Users.AnyAsync(u => u.Id == 1))
        {
            db.Users.Add(new User
            {
                Id = 1,
                Ci = 1000001,
                FirstName = "Sistema",
                LastName = "Bibliotecario",
                Username = "seed_librarian_1",
                PasswordHash = _librarian.PasswordHash,
                Role = "Librarian",
                IsLibraryComputerUser = false,
                Status = "Active",
                IsActive = true,
                CreatedAt = DateTime.Now
            });
            await db.SaveChangesAsync();
        }
        var suffix = Guid.NewGuid().ToString("N")[..8];
        _borrower = new User
        {
            Ci = Random.Shared.Next(50_000_000, 99_999_998),
            FirstName = $"Lector{suffix[..4]}",
            LastName = $"Prueba{suffix[4..]}",
            Username = $"lec_{suffix}",
            PasswordHash = _librarian.PasswordHash,
            Role = "User",
            IsLibraryComputerUser = false,
            Status = "Active",
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        db.Users.Add(_borrower);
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

        if (!await db.Copystatuses.AnyAsync(s => s.Id == 1))
            db.Copystatuses.Add(new Copystatus { Id = 1, Name = "Disponible" });
        if (!await db.Copystatuses.AnyAsync(s => s.Id == 2))
            db.Copystatuses.Add(new Copystatus { Id = 2, Name = "Prestado" });
        await db.SaveChangesAsync();

        for (var i = 1; i <= cantidadLibros; i++)
        {
            var suffix = Guid.NewGuid().ToString("N")[..6];
            var book = new Book
            {
                Title = $"Libro UI {i} {suffix}",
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
        Assert.NotNull(_librarian);
        Assert.NotNull(_borrower);
        Assert.Equal(cantidadLibros, _books.Count);

        await _loginPage.LoginAsync(_librarian!.Username, TestDatabaseHelper.DefaultTestPassword);
        await _loanPage.NavigateToCreateAsync();
        await _loanPage.SelectReaderByUsernameAsync(_borrower!.Username);

        foreach (var book in _books)
        {
            await _loanPage.SelectBookByTitleAsync(book.Title);
        }

        await _loanPage.SubmitLoanAsync();

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var createdLoan = await db.Loans
            .Where(l => l.BorrowerId == _borrower.Id)
            .OrderByDescending(l => l.Id)
            .FirstOrDefaultAsync();

        Assert.NotNull(createdLoan);
        _loanId = createdLoan!.Id;
    }

    [When("registro un préstamo para el lector con 1 libro")]
    public async Task WhenRegistroUnPrestamoParaElLectorConUnLibro()
    {
        await WhenRegistroUnPrestamoParaElLectorConLosLibros(1);
    }

    [Then("el préstamo debe crearse correctamente y las copias deben quedar en estado prestado")]
    public async Task ThenElPrestamoDebeCrearseCorrectamente()
    {
        Assert.NotNull(_loanId);
        Assert.NotNull(_borrower);

        await _loanPage.OpenLoanDetailsForBorrowerAsync($"{_borrower!.FirstName} {_borrower.LastName}");

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var loan = await db.Loans.FirstOrDefaultAsync(l => l.Id == _loanId.Value);
        Assert.NotNull(loan);
        Assert.Equal("Active", loan!.Status);

        var copyIds = _copies.Select(c => c.Id).ToList();
        var copies = await db.Copies.Where(c => copyIds.Contains(c.Id)).ToListAsync();
        Assert.All(copies, c => Assert.Equal((byte)2, c.StatusId));
    }

    [When("se registra la devolución de los libros con días de atraso")]
    public async Task WhenSeRegistraLaDevolucionConAtraso()
    {
        Assert.NotNull(_loanId);

        // Simular vencimiento pasado en BD para que el flujo UI detecte atraso y muestre vista previa de multa.
        await using (var db = TestDatabaseHelper.CreateDbContext(_connectionString))
        {
            var loan = await db.Loans.FirstAsync(l => l.Id == _loanId!.Value);
            loan.DueDate = DateTime.Now.AddDays(-5);
            await db.SaveChangesAsync();
        }

        await _page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.NetworkIdle });

        foreach (var book in _books)
        {
            await _loanDetailsPage.ReturnBookAsync(book.Title, expectFinePreview: true);
        }
    }

    [Then("las copias deben volver a estar disponibles, el préstamo debe completarse y se debe generar la multa correspondiente")]
    public async Task ThenLasCopiasDisponiblesPrestamoCompletadoYMultaGenerada()
    {
        Assert.NotNull(_loanId);
        Assert.True(await _loanDetailsPage.HasPendingFinesAsync(), "La sección de multas en la UI debe mostrar saldo pendiente.");

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var loan = await db.Loans.FirstOrDefaultAsync(l => l.Id == _loanId.Value);
        Assert.NotNull(loan);
        Assert.Equal("Completed", loan!.Status);

        var copyIds = _copies.Select(c => c.Id).ToList();
        var copies = await db.Copies.Where(c => copyIds.Contains(c.Id)).ToListAsync();
        Assert.All(copies, c => Assert.Equal((byte)1, c.StatusId));

        var fines = await db.Fines.Where(f => f.LoanId == _loanId.Value).ToListAsync();
        Assert.Equal(_books.Count, fines.Count);
        Assert.All(fines, f => Assert.True(f.Amount > 0));
    }

    [When("se registra la devolución de los libros dentro del plazo")]
    public async Task WhenSeRegistraLaDevolucionDentroDelPlazo()
    {
        foreach (var book in _books)
        {
            await _loanDetailsPage.ReturnBookAsync(book.Title, expectFinePreview: false);
        }
    }

    [Then("las copias deben volver a estar disponibles y el préstamo debe completarse sin generar multas")]
    public async Task ThenLasCopiasDisponiblesPrestamoCompletadoSinMultas()
    {
        Assert.NotNull(_loanId);
        Assert.True(await _loanDetailsPage.HasNoFinesMessageAsync(), "La UI debe indicar que no existen multas.");

        await using var db = TestDatabaseHelper.CreateDbContext(_connectionString);
        var loan = await db.Loans.FirstOrDefaultAsync(l => l.Id == _loanId.Value);
        Assert.NotNull(loan);
        Assert.Equal("Completed", loan!.Status);

        var copyIds = _copies.Select(c => c.Id).ToList();
        var copies = await db.Copies.Where(c => copyIds.Contains(c.Id)).ToListAsync();
        Assert.All(copies, c => Assert.Equal((byte)1, c.StatusId));

        var hasFines = await db.Fines.AnyAsync(f => f.LoanId == _loanId.Value);
        Assert.False(hasFines);
    }
}
