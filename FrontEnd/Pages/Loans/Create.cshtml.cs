using FrontEnd.DTOs;
using FrontEnd.Pages.Shared;
using FrontEnd.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrontEnd.Pages.Loans;

public class CreateModel : AuthorizedPageModel
{
    private readonly LoanService _loanService;
    private readonly BookService _bookService;
    private readonly UserService _userService;

    public CreateModel(
        LoanService loanService,
        BookService bookService,
        UserService userService)
    {
        _loanService = loanService;
        _bookService = bookService;
        _userService = userService;
    }

    public List<BookDto> SelectedBooks { get; private set; } = new();
    public UserListDto? SelectedReader { get; private set; }

    [BindProperty]
    public int SelectedBorrowerId { get; set; }

    [BindProperty]
    public List<int> SelectedBookIds { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!IsInAnyRole("Admin", "Librarian"))
            return RedirectToPage("/AccessDenied");

        await LoadSelectedBooksAsync();
        await LoadSelectedReaderAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!IsInAnyRole("Admin", "Librarian"))
            return RedirectToPage("/AccessDenied");

        if (SelectedBorrowerId <= 0 || SelectedBookIds == null || !SelectedBookIds.Any())
        {
            ErrorMessage = "Seleccione un lector y al menos un libro.";
            await LoadSelectedBooksAsync();
            await LoadSelectedReaderAsync();
            return Page();
        }

        var (success, message, loanId) = await _loanService.CreateLoanAsync(SelectedBorrowerId, SelectedBookIds);

        if (!success)
        {
            ErrorMessage = message;
            await LoadSelectedBooksAsync();
            await LoadSelectedReaderAsync();
            return Page();
        }

        TempData["Success"] = "Préstamo creado correctamente.";
        return RedirectToPage("/Loans/Index");
    }

    public async Task<IActionResult> OnGetReadersAsync(string? q, int page = 0)
    {
        if (!IsInAnyRole("Admin", "Librarian"))
            return new StatusCodeResult(403);
        if (page < 0 || page > 1000000)
            return new BadRequestResult();
        try
        {
            var result = await _userService.SearchReadersAsync(q ?? string.Empty, page);
            return new JsonResult(result);
        }
        catch (HttpRequestException)
        {
            return new StatusCodeResult(502);
        }
    }

    public async Task<IActionResult> OnGetBooksAsync(string? q, int page = 0)
    {
        if (!IsInAnyRole("Admin", "Librarian"))
            return new StatusCodeResult(403);
        if (page < 0 || page > 1000000)
            return new BadRequestResult();
        try
        {
            return new JsonResult(await _bookService.SearchLoanCatalogAsync(q ?? string.Empty, page));
        }
        catch (HttpRequestException)
        {
            return new StatusCodeResult(502);
        }
    }

    private async Task LoadSelectedBooksAsync()
    {
        // Recuperar únicamente los libros seleccionados al volver por un error.
        foreach (var id in (SelectedBookIds ?? new List<int>()).Where(id => id > 0).Distinct())
        {
            BookDto? book = null;
            try
            {
                var result = await _bookService.SearchLoanCatalogAsync(string.Empty, bookId: id);
                book = result.Items.FirstOrDefault();
            }
            catch (HttpRequestException)
            {
                // No ocultar el mensaje de validación si falla la consulta auxiliar.
            }
            SelectedBooks.Add(book ?? new BookDto { Id = id, Title = $"Libro #{id}" });
        }
    }

    private async Task LoadSelectedReaderAsync()
    {
        if (SelectedBorrowerId > 0 && SelectedBorrowerId <= ushort.MaxValue)
        {
            var result = await _userService.SearchReadersAsync(
                string.Empty, readerId: SelectedBorrowerId);
            SelectedReader = result.Items.FirstOrDefault();
        }
    }
}
