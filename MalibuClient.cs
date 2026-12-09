using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Malibu.AI;

public sealed class MalibuClient
{
    public const string DefaultBaseUrl = "https://api.malibu.tech/v1";
    public const string DefaultModel = "deepseek/deepseek-v4.1-flash";
    public const string TeeModel = "deepseek/deepseek-v4.1-flash-uncensored-tee";

    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly HttpClient _http;

    public MalibuClient(string? apiKey = null, string baseUrl = DefaultBaseUrl, HttpClient? http = null)
    {
        _apiKey = (apiKey ?? Environment.GetEnvironmentVariable("MALIBU_API_KEY") ?? "").Trim();
        _baseUrl = baseUrl.TrimEnd('/');
        _http = http ?? new HttpClient();
    }

    public async Task<string> ChatAsync(string prompt, string model = DefaultModel, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("MALIBU_API_KEY is required (https://malibu.tech/console/keys/?ref=ghsdkdotnet)");
        using var req = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/chat/completions");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        var payload = JsonSerializer.Serialize(new { model, messages = new[] { new { role = "user", content = prompt } } });
        req.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStringAsync(ct);
    }
}
