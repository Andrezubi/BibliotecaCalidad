using Microsoft.Playwright;
using PruebasIntegracion.Pages.Common;

namespace PruebasIntegracion.Pages.ProcesoPrincipal;

/// <summary>
/// Page Object unificado para Devolución y Multas dentro de /Loans/Details/{id}.
/// </summary>
public sealed class LoanDetailsPage : BasePage
{
    private ILocator ConfirmReturnModal => Page.Locator("#modalConfirmarDevolucion");
    private ILocator ContinueReturnButton => Page.Locator("#aceptarDevolucionBtn");
    private ILocator FinePreviewModal => Page.Locator("#reciboModal");
    private ILocator ConfirmReturnWithFineButton => Page.Locator("#confirmReturnBtn");
    private ILocator FinesSection => Page.Locator("#multas");

    public LoanDetailsPage(IPage page) : base(page) { }

    /// <summary>
    /// Devuelve un libro desde la tabla de ítems de Details.
    /// Maneja tanto el flujo sin multa (cierra modal y recarga) como el flujo con vista previa de multa.
    /// </summary>
    public async Task ReturnBookAsync(string bookTitle, bool expectFinePreview)
    {
        var row = Page.Locator("table tbody tr").Filter(new LocatorFilterOptions
        {
            HasText = bookTitle
        }).First;

        var returnBtn = row.Locator("button:has-text('Devolver')");
        await returnBtn.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await returnBtn.ClickAsync();

        await ConfirmReturnModal.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await ContinueReturnButton.ClickAsync();

        if (expectFinePreview)
        {
            await FinePreviewModal.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
            await ConfirmReturnWithFineButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
            await ConfirmReturnWithFineButton.ClickAsync();
        }

        // Tras confirmar la devolución, la vista ejecuta window.location.reload().
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await row.Locator("button:has-text('Devolver')").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden
        });
    }

    public async Task<bool> HasPendingFinesAsync()
    {
        var pendingText = await FinesSection.Locator(".text-danger").First.InnerTextAsync();
        return !string.IsNullOrWhiteSpace(pendingText) && !pendingText.Contains("Bs 0.00", StringComparison.Ordinal);
    }

    public async Task<bool> HasNoFinesMessageAsync()
    {
        var infoAlert = FinesSection.Locator(".alert-info");
        return await infoAlert.IsVisibleAsync();
    }

    public async Task<string> GetLoanStatusBadgeTextAsync()
    {
        // Primer badge de estado en la cabecera de detalles o tabla de resumen.
        var badge = Page.Locator(".card-custom .badge").First;
        return (await badge.InnerTextAsync()).Trim();
    }
}
