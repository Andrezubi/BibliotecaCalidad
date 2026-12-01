using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace FrontEnd.Services;

internal static class CatalogMutationResponse
{
    public static async Task<(bool Success, string Message)> SendAsync(
        HttpClient client, HttpMethod method, string url, object? payload,
        string successMessage)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url);
            if (payload is not null)
                request.Content = JsonContent.Create(payload);

            using var response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return (true, successMessage);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return (false, "El registro no existe o ya no está activo.");

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                return (false, "No tienes permiso para realizar esta operación.");

            if ((int)response.StatusCode >= 500)
                return (false, "El servidor no pudo completar la operación. Revisa el Backend.");

            var body = await response.Content.ReadAsStringAsync();
            return (false, ReadError(body) ?? "No se pudo completar la operación.");
        }
        catch (HttpRequestException)
        {
            return (false, "No se pudo conectar con el servidor.");
        }
        catch (TaskCanceledException)
        {
            return (false, "El servidor tardó demasiado en responder. Comprueba el listado antes de reintentar.");
        }
    }

    private static string? ReadError(string body)
    {
        try
        {
            using var json = JsonDocument.Parse(body);
            var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return null;

            if (root.TryGetProperty("errors", out var errors) &&
                errors.ValueKind == JsonValueKind.Object)
            {
                var messages = new List<string>();
                foreach (var error in errors.EnumerateObject())
                {
                    if (error.Value.ValueKind != JsonValueKind.Array)
                        continue;
                    foreach (var message in error.Value.EnumerateArray())
                    {
                        if (message.ValueKind == JsonValueKind.String &&
                            message.GetString() is { Length: > 0 } text)
                            messages.Add(text);
                    }
                }
                if (messages.Count > 0)
                    return string.Join(" ", messages);
            }

            foreach (var key in new[] { "message", "title" })
            {
                if (root.TryGetProperty(key, out var value) &&
                    value.ValueKind == JsonValueKind.String &&
                    value.GetString() is { Length: > 0 } text)
                    return text;
            }
        }
        catch (JsonException)
        {
            // El Backend puede devolver una respuesta sin JSON.
        }
        return null;
    }
}
