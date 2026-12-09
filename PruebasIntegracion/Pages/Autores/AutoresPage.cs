using Microsoft.Playwright;
using PruebasIntegracion.Pages.Common;

namespace PruebasIntegracion.Pages.Autores;

public sealed record UiFormSubmitResult(bool Accepted, bool BlockedByHtml5, string ErrorMessage, List<string> InvalidFields);

public sealed class AutoresPage : BasePage
{
    private ILocator NewAuthorButton => Page.Locator("a:has-text('Nuevo autor')").First;
    private ILocator FirstNameInput => Page.Locator("#Input_FirstName");
    private ILocator LastNameInput => Page.Locator("#Input_LastName");
    private ILocator SaveButton => Page.Locator("form button[type='submit']:has-text('Guardar')");
    private ILocator ConfirmDeleteButton => Page.Locator("form button.btn-danger[type='submit']:has-text('Eliminar')");
    private ILocator TableRows => Page.Locator("table tbody tr");

    public AutoresPage(IPage page) : base(page) { }

    public Task NavigateAsync() => base.NavigateAsync("/Authors");

    public async Task OpenCreateFormAsync()
    {
        await NewAuthorButton.ClickAsync();
        await FirstNameInput.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
    }

    public async Task OpenEditFormByIdAsync(uint authorId)
    {
        var row = RowById(authorId);
        await row.Locator("a:has-text('Editar')").ClickAsync();
        await FirstNameInput.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
    }

    public async Task<UiFormSubmitResult> FillAndSubmitAsync(string firstName, string lastName)
    {
        await FillAllowingOverflowAsync(FirstNameInput, firstName);
        await FillAllowingOverflowAsync(LastNameInput, lastName);

        var invalidFields = new List<string>();
        if (!await IsHtml5ValidAsync(FirstNameInput))
            invalidFields.Add("FirstName");
        if (!await IsHtml5ValidAsync(LastNameInput))
            invalidFields.Add("LastName");

        if (invalidFields.Count > 0)
        {
            // Disparamos el submit para que el navegador muestre la validación nativa sin esperar navegación.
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
        var serverInvalidFields = await CollectServerInvalidFieldsAsync();
        return new UiFormSubmitResult(false, false, error, serverInvalidFields);
    }

    public async Task DeleteByIdAsync(uint authorId)
    {
        var row = RowById(authorId);
        await row.Locator("a:has-text('Eliminar')").ClickAsync();
        await ConfirmDeleteButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await ConfirmDeleteButton.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task<int> GetListedAuthorsCountAsync()
    {
        return await TableRows.CountAsync();
    }

    public async Task<bool> IsAuthorVisibleInTableAsync(string firstName, string lastName)
    {
        var count = await TableRows.CountAsync();
        for (int i = 0; i < count; i++)
        {
            var row = TableRows.Nth(i);
            var cells = row.Locator("td");
            var fn = (await cells.Nth(1).InnerTextAsync()).Trim();
            var ln = (await cells.Nth(2).InnerTextAsync()).Trim();
            if (string.Equals(fn, firstName, StringComparison.Ordinal) &&
                string.Equals(ln, lastName, StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }

    public async Task<bool> IsAuthorIdVisibleInTableAsync(uint authorId)
    {
        return await RowById(authorId).CountAsync() > 0;
    }

    private ILocator RowById(uint authorId)
    {
        return Page.Locator("table tbody tr").Filter(new LocatorFilterOptions
        {
            Has = Page.Locator($"td:first-child:text-is('{authorId}')")
        }).First;
    }

    private async Task<List<string>> CollectServerInvalidFieldsAsync()
    {
        var fields = new List<string>();
        var fnError = Page.Locator("span[data-valmsg-for='Input.FirstName']");
        if (await fnError.IsVisibleAsync() && !string.IsNullOrWhiteSpace(await fnError.InnerTextAsync()))
            fields.Add("FirstName");

        var lnError = Page.Locator("span[data-valmsg-for='Input.LastName']");
        if (await lnError.IsVisibleAsync() && !string.IsNullOrWhiteSpace(await lnError.InnerTextAsync()))
            fields.Add("LastName");

        var summary = await GetValidationSummaryAsync();
        if (!string.IsNullOrWhiteSpace(summary))
        {
            if (summary.Contains("nombre", StringComparison.OrdinalIgnoreCase) && !fields.Contains("FirstName"))
                fields.Add("FirstName");
            if (summary.Contains("apellido", StringComparison.OrdinalIgnoreCase) && !fields.Contains("LastName"))
                fields.Add("LastName");
        }

        return fields;
    }
}
