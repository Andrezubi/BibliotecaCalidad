using Microsoft.Playwright;

namespace PruebasIntegracion.Pages.Common;

public sealed class NavigationPage : BasePage
{
    public NavigationPage(IPage page) : base(page) { }

    public async Task GoToAuthorsAsync()
    {
        var link = Page.Locator("nav a[href='/Authors']").First;
        if (await link.IsVisibleAsync())
        {
            await link.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            return;
        }

        await NavigateAsync("/Authors");
    }

    public async Task GoToCategoriesAsync()
    {
        var link = Page.Locator("nav a[href='/Categories']").First;
        if (await link.IsVisibleAsync())
        {
            await link.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            return;
        }

        await NavigateAsync("/Categories");
    }

    public async Task GoToLoansAsync()
    {
        var link = Page.Locator("nav a[href='/Loans']").First;
        if (await link.IsVisibleAsync())
        {
            await link.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            return;
        }

        await NavigateAsync("/Loans");
    }
}
