using Microsoft.Playwright;
using PruebasIntegracion.Pages.Common;

namespace PruebasIntegracion.Pages.ProcesoPrincipal;

public sealed class LoanPage : BasePage
{
    private ILocator ReaderSearchInput => Page.Locator("#readerSearch");
    private ILocator ReaderDropdown => Page.Locator("#readerDropdown");
    private ILocator BookSearchInput => Page.Locator("#bookSearch");
    private ILocator BookDropdown => Page.Locator("#bookDropdown");
    private ILocator SubmitLoanButton => Page.Locator("#submitLoanBtn");

    public LoanPage(IPage page) : base(page) { }

    public Task NavigateToIndexAsync() => base.NavigateAsync("/Loans");
    public Task NavigateToCreateAsync() => base.NavigateAsync("/Loans/Create");

    public async Task SelectReaderByUsernameAsync(string username)
    {
        await ReaderSearchInput.ClickAsync();
        await ReaderSearchInput.FillAsync(username);
        await ReaderDropdown.Locator($"xpath=self::*[@data-state='ready']").WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Attached });

        var option = Page.Locator("#readersContainer .reader-option").Filter(new LocatorFilterOptions
        {
            HasText = username
        }).First;
        await option.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await option.Locator("input.reader-radio").ClickAsync();
    }

    public async Task SelectBookByTitleAsync(string title)
    {
        await BookSearchInput.ClickAsync();
        await BookSearchInput.FillAsync(title);
        await BookDropdown.Locator("xpath=self::*[@data-state='ready']").WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Attached });

        var option = Page.Locator("#booksContainer .book-option").Filter(new LocatorFilterOptions
        {
            HasText = title
        }).First;
        await option.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await option.Locator("input.book-checkbox").CheckAsync();
    }

    public async Task SubmitLoanAsync()
    {
        await SubmitLoanButton.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var error = await GetErrorAlertAsync();
        if (!string.IsNullOrWhiteSpace(error))
        {
            throw new InvalidOperationException($"Error al crear préstamo desde la UI: {error}");
        }
    }

    public async Task OpenLoanDetailsForBorrowerAsync(string borrowerFullName)
    {
        await NavigateToIndexAsync();
        var row = Page.Locator("table tbody tr").Filter(new LocatorFilterOptions
        {
            HasText = borrowerFullName
        }).First;
        await row.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await row.Locator("a[title='Ver detalles']").ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}
