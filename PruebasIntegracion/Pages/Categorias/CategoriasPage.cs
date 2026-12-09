using Microsoft.Playwright;
using PruebasIntegracion.Pages.Autores;
using PruebasIntegracion.Pages.Common;

namespace PruebasIntegracion.Pages.Categorias;

public sealed class CategoriasPage : BasePage
{
    private ILocator NewCategoryButton => Page.Locator("a:has-text('Nueva categoría')").First;
    private ILocator NameInput => Page.Locator("#Input_Name");
    private ILocator DescriptionInput => Page.Locator("#Input_Description");
    private ILocator SaveButton => Page.Locator("form button[type='submit']:has-text('Guardar')");
    private ILocator ConfirmDeleteButton => Page.Locator("form button.btn-danger[type='submit']:has-text('Eliminar')");
    private ILocator TableRows => Page.Locator("table tbody tr");

    public CategoriasPage(IPage page) : base(page) { }

    public Task NavigateAsync() => base.NavigateAsync("/Categories");

    public async Task OpenCreateFormAsync()
    {
        await NewCategoryButton.ClickAsync();
        await NameInput.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
    }

    public async Task OpenEditFormByIdAsync(byte categoryId)
    {
        var row = RowById(categoryId);
        await row.Locator("a:has-text('Editar')").ClickAsync();
        await NameInput.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
    }

    public async Task<UiFormSubmitResult> FillAndSubmitAsync(string name, string? description)
    {
        await FillAllowingOverflowAsync(NameInput, name);
        await FillAllowingOverflowAsync(DescriptionInput, description ?? string.Empty);

        var invalidFields = new List<string>();
        if (!await IsHtml5ValidAsync(NameInput))
            invalidFields.Add("Name");
        if (!await IsHtml5ValidAsync(DescriptionInput))
            invalidFields.Add("Description");

        if (invalidFields.Count > 0)
        {
            await SaveButton.ClickAsync();
            return new UiFormSubmitResult(
                Accepted: false,
                BlockedByHtml5: true,
                ErrorMessage: $"Validación HTML5 requerida en: {string.Join(", ", invalidFields)}",
                InvalidFields: invalidFields);
        }

        await SaveButton.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var success = await GetSuccessAlertAsync();
        if (!string.IsNullOrWhiteSpace(success))
        {
            return new UiFormSubmitResult(true, false, string.Empty, invalidFields);
        }

        var error = await GetErrorAlertAsync() ?? await GetValidationSummaryAsync() ?? "Error de validación en el formulario.";
        return new UiFormSubmitResult(false, false, error, invalidFields);
    }

    public async Task DeleteByIdAsync(byte categoryId)
    {
        var row = RowById(categoryId);
        await row.Locator("a:has-text('Eliminar')").ClickAsync();
        await ConfirmDeleteButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await ConfirmDeleteButton.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task<int> GetListedCategoriesCountAsync()
    {
        return await TableRows.CountAsync();
    }

    public async Task<bool> IsCategoryIdVisibleInTableAsync(byte categoryId)
    {
        return await RowById(categoryId).CountAsync() > 0;
    }

    private ILocator RowById(byte categoryId)
    {
        return Page.Locator("table tbody tr").Filter(new LocatorFilterOptions
        {
            Has = Page.Locator($"td:first-child:text-is('{categoryId}')")
        }).First;
    }
}
