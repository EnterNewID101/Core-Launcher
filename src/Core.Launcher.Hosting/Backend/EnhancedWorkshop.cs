using System.Net.Http;
using System.Text.Json;

namespace Core.Launcher.Hosting.Backend;

/// <summary>Probe only the launcher's own local backend. Never forward to another host or download anything.</summary>
public static class EnhancedWorkshop
{
    public static Uri? Url(BackendEndpoint? endpoint) =>
        endpoint is { Host: "127.0.0.1", Secure: false, Port: >= 1 and <= 65535 }
            ? new Uri(endpoint.Url + "/enhanced/") : null;

    public static async Task<bool> IsAvailableAsync(Uri url, HttpClient client, CancellationToken token = default)
    {
        if (url is not { Scheme: "http", Host: "127.0.0.1", AbsolutePath: "/enhanced/", UserInfo: "", Query: "", Fragment: "" })
            return false;
        try
        {
            using var response = await client.GetAsync(new Uri(url, "api/health"), HttpCompletionOption.ResponseContentRead, token);
            if (!response.IsSuccessStatusCode) return false;
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
            var root = json.RootElement;
            return root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("name", out var name) && name.ValueKind == JsonValueKind.String &&
                name.GetString() == "Core-Enhanced" &&
                root.TryGetProperty("apiVersion", out var version) && version.ValueKind == JsonValueKind.Number &&
                version.TryGetInt32(out var number) && number == 1;
        }
        catch (HttpRequestException) { return false; }
        catch (OperationCanceledException) { return false; }
        catch (JsonException) { return false; }
    }

    public static async Task<bool> IsAvailableAsync(Uri url)
    {
        using var handler = new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false };
        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(3), MaxResponseContentBufferSize = 64 * 1024 };
        return await IsAvailableAsync(url, client);
    }
}
