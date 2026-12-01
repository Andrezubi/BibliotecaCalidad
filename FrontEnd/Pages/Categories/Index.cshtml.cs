using System.ComponentModel.DataAnnotations;
using FrontEnd.DTOs;
using FrontEnd.Pages.Shared;
using FrontEnd.Services;
using Microsoft.AspNetCore.Mvc;

namespace FrontEnd.Pages.Categories;

public class IndexModel : AuthorizedPageModel
{
    private readonly CategoryService _service;

    public IndexModel(CategoryService service)
    {
        _service = service;
    }

    public List<CategoryDto> Categories { get; private set; } = new();
    public bool CanManage => IsInAnyRole("Admin", "Librarian");
    public bool ShowForm { get; private set; }
    public CategoryDto? DeleteTarget { get; private set; }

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
            Name = item.Name,
            Description = item.Description,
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

        var dto = new CreateCategoryDto
        {
            Name = Input.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(Input.Description) ? null : Input.Description.Trim(),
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
        Categories = (await _service.GetAllAsync()).ToList();
    }

    private IActionResult MissingRecord()
    {
        TempData["Error"] = "El registro no existe o ya no está activo.";
        return RedirectToPage("./Index");
    }

    private static bool ValidId(int id) => id is > 0 and <= byte.MaxValue;

    public sealed class FormInput
    {
        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "Nombre es obligatorio.")]
        [StringLength(50, ErrorMessage = "Nombre no puede superar los 50 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Descripción")]
        [StringLength(500, ErrorMessage = "Descripción no puede superar los 500 caracteres.")]
        public string? Description { get; set; }
    }
}
