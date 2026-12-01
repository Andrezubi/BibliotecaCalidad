using System.ComponentModel.DataAnnotations;
using FrontEnd.DTOs;
using FrontEnd.Pages.Shared;
using FrontEnd.Services;
using Microsoft.AspNetCore.Mvc;

namespace FrontEnd.Pages.Authors;

public class IndexModel : AuthorizedPageModel
{
    private readonly AuthorService _service;

    public IndexModel(AuthorService service)
    {
        _service = service;
    }

    public List<AuthorDto> Authors { get; private set; } = new();
    public bool CanManage => IsInAnyRole("Admin", "Librarian");
    public bool ShowForm { get; private set; }
    public AuthorDto? DeleteTarget { get; private set; }

    [BindProperty]
    public int? EditId { get; set; }

    [BindProperty]
    public FormInput Input { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnGetCreateAsync()
    {
        if (!CanManage) return RedirectToPage("/AccessDenied");
        ShowForm = true;
        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnGetEditAsync(int id)
    {
        if (!CanManage) return RedirectToPage("/AccessDenied");
        if (!ValidId(id)) return NotFound();
        var item = await _service.GetByIdAsync(id);
        if (item is null) return MissingRecord();

        EditId = id;
        Input = new FormInput
        {
            FirstName = item.FirstName,
            LastName = item.LastName,
        };
        ShowForm = true;
        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!CanManage) return RedirectToPage("/AccessDenied");
        ShowForm = true;
        if (!ModelState.IsValid)
        {
            await LoadAsync();
            return Page();
        }

        var dto = new CreateAuthorDto
        {
            FirstName = Input.FirstName.Trim(),
            LastName = Input.LastName.Trim(),
        };

        (bool Success, string Message) result;
        if (EditId is int id)
        {
            if (!ValidId(id)) return NotFound();
            var current = await _service.GetByIdAsync(id);
            if (current is null) return MissingRecord();
            // Conserva el usuario asociado al registro existente.
            dto.UserId = current.UserId;
            result = await _service.UpdateAsync(id, dto);
        }
        else
        {
            result = await _service.CreateAsync(dto);
        }

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await LoadAsync();
            return Page();
        }

        TempData["Success"] = result.Message;
        return RedirectToPage("./Index");
    }

    public async Task<IActionResult> OnGetConfirmDeleteAsync(int id)
    {
        if (!CanManage) return RedirectToPage("/AccessDenied");
        if (!ValidId(id)) return NotFound();
        DeleteTarget = await _service.GetByIdAsync(id);
        if (DeleteTarget is null) return MissingRecord();
        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!CanManage) return RedirectToPage("/AccessDenied");
        if (!ValidId(id)) return NotFound();
        var result = await _service.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToPage("./Index");
    }

    private async Task LoadAsync()
    {
        Authors = (await _service.GetAllAsync()).ToList();
    }

    private IActionResult MissingRecord()
    {
        TempData["Error"] = "El registro no existe o ya no está activo.";
        return RedirectToPage("./Index");
    }

    private static bool ValidId(int id) => id > 0;

    public sealed class FormInput
    {
        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "Nombre es obligatorio.")]
        [StringLength(50, ErrorMessage = "Nombre no puede superar los 50 caracteres.")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Apellido")]
        [Required(ErrorMessage = "Apellido es obligatorio.")]
        [StringLength(50, ErrorMessage = "Apellido no puede superar los 50 caracteres.")]
        public string LastName { get; set; } = string.Empty;
    }
}
