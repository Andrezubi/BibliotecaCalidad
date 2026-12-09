namespace PruebasIntegracion.Support;

public static class TestConfig
{
    public static string FrontEndUrl { get; private set; } =
        (Environment.GetEnvironmentVariable("BC_FRONTEND_URL") ?? "https://localhost:7001").TrimEnd('/');

    public static string BackendUrl { get; private set; } =
        (Environment.GetEnvironmentVariable("BC_API_URL") ?? "https://localhost:7118").TrimEnd('/');

    public static bool Headless =>
        !string.Equals(Environment.GetEnvironmentVariable("BC_HEADLESS"), "false", StringComparison.OrdinalIgnoreCase);

    public static void SetResolvedUrls(string frontEndUrl, string backendUrl)
    {
        FrontEndUrl = frontEndUrl.TrimEnd('/');
        BackendUrl = backendUrl.TrimEnd('/');
    }
}
