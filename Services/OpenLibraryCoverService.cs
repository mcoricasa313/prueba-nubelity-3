using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using pruebatecnica.nubelity.Options;

namespace pruebatecnica.nubelity.Services;

/// <summary>
/// Obtiene la URL de portada vía HttpClient contra la API REST de Open Library (format=json).
/// </summary>
public sealed class OpenLibraryCoverService : IOpenLibraryCoverService
{
    private readonly HttpClient _httpClient;
    private readonly OpenLibraryOptions _options;

    public OpenLibraryCoverService(HttpClient httpClient, IOptions<OpenLibraryOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<string> GetCoverUrlAsync(string normalizedIsbn, CancellationToken cancellationToken = default)
    {
        var key = $"ISBN:{normalizedIsbn}";
        var url =
            $"{_options.BooksApiBaseUrl.TrimEnd('/')}?bibkeys={Uri.EscapeDataString(key)}&format=json";

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return FallbackCoverUrl(normalizedIsbn);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        if (!doc.RootElement.TryGetProperty(key, out var book))
            return FallbackCoverUrl(normalizedIsbn);

        if (book.TryGetProperty("thumbnail_url", out var thumb) && thumb.GetString() is { Length: > 0 } t)
            return t;

        if (book.TryGetProperty("preview_url", out var preview) && preview.GetString() is { Length: > 0 } p)
            return p;

        if (book.TryGetProperty("cover", out var cover))
        {
            if (cover.TryGetProperty("large", out var large) && large.GetString() is { Length: > 0 } u)
                return u;
            if (cover.TryGetProperty("medium", out var medium) && medium.GetString() is { Length: > 0 } u2)
                return u2;
            if (cover.TryGetProperty("small", out var small) && small.GetString() is { Length: > 0 } u3)
                return u3;
        }

        return FallbackCoverUrl(normalizedIsbn);
    }

    private static string FallbackCoverUrl(string normalizedIsbn) =>
        $"https://covers.openlibrary.org/b/isbn/{Uri.EscapeDataString(normalizedIsbn)}-L.jpg";
}
