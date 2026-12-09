using Microsoft.Playwright;

namespace PruebasIntegracion.Pages.Common;

public sealed class LoginPage : BasePage
{
    private ILocator UsernameInput => Page.Locator("input[name='Login.Username']");
    private ILocator PasswordInput => Page.Locator("input[name='Login.Password']");
    private ILocator SubmitButton => Page.Locator("button.auth-submit[type='submit']");

    public LoginPage(IPage page) : base(page) { }

    public Task NavigateAsync() => base.NavigateAsync("/Auth/Login");

    public async Task LoginAsync(string username, string password)
    {
        await NavigateAsync();
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await SubmitButton.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        if (Page.Url.Contains("/Auth/Login", StringComparison.OrdinalIgnoreCase))
        {
            var error = await GetErrorAlertAsync() ?? "No se pudo iniciar sesión.";
            throw new InvalidOperationException(
                $"Falló el inicio de sesión para '{username}': {error}. " +
                "Verifica que Backend esté ejecutándose contra la base de datos 'biblioteca_test' " +
                "(ej. definiendo $env:ConnectionStrings__LibraryDatabase antes de 'dotnet run --project Backend').");
        }
    }
}
