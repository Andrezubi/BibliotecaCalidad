using System.Net;
using Microsoft.Playwright;
using PruebasIntegracion.Support;
using Reqnroll.BoDi;

namespace PruebasIntegracion.Hooks;

[Binding]
public sealed class PlaywrightHooks
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;

    private readonly IObjectContainer _container;
    private readonly ScenarioContext _scenarioContext;
    private IBrowserContext? _context;
    private IPage? _page;

    public PlaywrightHooks(IObjectContainer container, ScenarioContext scenarioContext)
    {
        _container = container;
        _scenarioContext = scenarioContext;
    }

    [BeforeTestRun]
    public static async Task VerifyServicesAndLaunchBrowserAsync()
    {
        var configuration = TestDatabaseHelper.BuildConfiguration();
        var connectionString = TestDatabaseHelper.GetConnectionString(configuration);
        await using (var db = TestDatabaseHelper.CreateDbContext(connectionString))
        {
            await db.Database.EnsureCreatedAsync();
        }

        var backendUrl = await ResolveRunningServiceAsync(
            Environment.GetEnvironmentVariable("BC_API_URL"),
            new[] { "https://localhost:7118/api/Author", "http://localhost:5232/api/Author" },
            "Backend",
            "dotnet run --project Backend --launch-profile https");

        var frontEndUrl = await ResolveRunningServiceAsync(
            Environment.GetEnvironmentVariable("BC_FRONTEND_URL"),
            new[] { "https://localhost:7001/Auth/Login", "http://localhost:5155/Auth/Login" },
            "FrontEnd",
            "dotnet run --project FrontEnd --launch-profile https");

        TestConfig.SetResolvedUrls(
            frontEndUrl.Replace("/Auth/Login", "", StringComparison.OrdinalIgnoreCase),
            backendUrl.Replace("/api/Author", "", StringComparison.OrdinalIgnoreCase));

        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = TestConfig.Headless
        });
    }

    [AfterTestRun]
    public static async Task CloseBrowserAsync()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;
    }

    [BeforeScenario(Order = 0)]
    public async Task CreatePageContextAsync()
    {
        if (_browser is null)
        {
            throw new InvalidOperationException("El navegador Playwright no fue inicializado en BeforeTestRun.");
        }

        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = TestConfig.FrontEndUrl,
            IgnoreHTTPSErrors = true,
            ViewportSize = new ViewportSize { Width = 1366, Height = 900 }
        });

        _page = await _context.NewPageAsync();
        _page.SetDefaultTimeout(15000);
        _container.RegisterInstanceAs(_page);
    }

    [AfterScenario(Order = 100)]
    public async Task CaptureOnFailureAndCloseContextAsync()
    {
        try
        {
            if (_page is not null && _scenarioContext.TestError is not null)
            {
                var dir = Path.Combine(AppContext.BaseDirectory, "Screenshots");
                Directory.CreateDirectory(dir);
                var safeName = string.Concat(_scenarioContext.ScenarioInfo.Title
                    .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                var filePath = Path.Combine(dir, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                await _page.ScreenshotAsync(new PageScreenshotOptions { Path = filePath, FullPage = true });
            }
        }
        catch
        {
            // No bloquear la limpieza si falla la captura de pantalla.
        }
        finally
        {
            if (_context is not null)
            {
                await _context.CloseAsync();
                _context = null;
            }
        }
    }

    private static async Task<string> ResolveRunningServiceAsync(
        string? configuredBaseUrl,
        string[] defaultProbeUrls,
        string serviceName,
        string startCommandHint)
    {
        using var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(5) };

        var candidates = string.IsNullOrWhiteSpace(configuredBaseUrl)
            ? defaultProbeUrls
            : new[] { configuredBaseUrl.TrimEnd('/') + (serviceName == "Backend" ? "/api/Author" : "/Auth/Login") };

        var errors = new List<string>();
        foreach (var url in candidates)
        {
            try
            {
                using var response = await client.GetAsync(url);
                if ((int)response.StatusCode < 500 && response.StatusCode != HttpStatusCode.NotFound)
                {
                    return url;
                }
                errors.Add($"{url} -> HTTP {(int)response.StatusCode}");
            }
            catch (Exception ex)
            {
                errors.Add($"{url} -> {ex.Message}");
            }
        }

        throw new InvalidOperationException(
            $"El servicio {serviceName} no está en ejecución o no responde correctamente. " +
            $"Inícialo antes de ejecutar las pruebas UI (por ejemplo: `{startCommandHint}`). " +
            $"Intentos: {string.Join(" | ", errors)}");
    }
}
