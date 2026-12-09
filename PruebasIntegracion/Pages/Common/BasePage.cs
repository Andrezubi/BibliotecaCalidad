using Microsoft.Playwright;

namespace PruebasIntegracion.Pages.Common;

public abstract class BasePage
{
    protected IPage Page { get; }

    protected BasePage(IPage page)
    {
        Page = page;
    }

    public virtual async Task NavigateAsync(string relativePath)
    {
        await Page.GotoAsync(relativePath, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        });
    }

    /// <summary>
    /// Rellena un campo eliminando temporalmente maxlength cuando el valor excede el límite HTML
    /// para permitir probar validaciones de borde del servidor (ej. A*51 o A*501).
    /// </summary>
    protected async Task FillAllowingOverflowAsync(ILocator input, string value)
    {
        var maxLengthAttr = await input.GetAttributeAsync("maxlength");
        if (int.TryParse(maxLengthAttr, out var maxLen) && value.Length > maxLen)
        {
            await input.EvaluateAsync("el => el.removeAttribute('maxlength')");
        }

        await input.FillAsync(value);
    }

    protected async Task<bool> IsHtml5ValidAsync(ILocator input)
    {
        return await input.EvaluateAsync<bool>("el => el.checkValidity()");
    }

    public async Task<string?> GetSuccessAlertAsync()
    {
        var alert = Page.Locator(".alert-success").First;
        return await alert.IsVisibleAsync() ? (await alert.InnerTextAsync()).Trim() : null;
    }

    public async Task<string?> GetErrorAlertAsync()
    {
        var alert = Page.Locator(".alert-danger").First;
        return await alert.IsVisibleAsync() ? (await alert.InnerTextAsync()).Trim() : null;
    }

    public async Task<string?> GetValidationSummaryAsync()
    {
        var summary = Page.Locator("[data-valmsg-summary='true'], .validation-summary-errors").First;
        if (!await summary.IsVisibleAsync())
            return null;

        var text = (await summary.InnerTextAsync()).Trim();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }
}
