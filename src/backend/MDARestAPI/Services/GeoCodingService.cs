using System.Text.Json;
using MDADomain.Services;

namespace MDARestAPI.Services;

/// <summary>
/// Implémentation du géocodage via l'API Nominatim (OpenStreetMap) — gratuite, sans clé.
/// </summary>
public class GeoCodingService(IHttpClientFactory httpClientFactory, ILogger<GeoCodingService> logger)
    : IGeoCodingService
{
    private const string NOMINATIM_BASE_URL = "https://nominatim.openstreetmap.org/search";

    /// <inheritdoc />
    public async Task<(double Latitude, double Longitude)> GeocodeAsync(
        string? street, string? city, string? postalCode)
    {
        // Si aucune information d'adresse n'est fournie, on retourne (0, 0)
        if (string.IsNullOrWhiteSpace(street) &&
            string.IsNullOrWhiteSpace(city) &&
            string.IsNullOrWhiteSpace(postalCode))
        {
            return (0, 0);
        }

        try
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(street))     parts.Add(street.Trim());
            if (!string.IsNullOrWhiteSpace(postalCode)) parts.Add(postalCode.Trim());
            if (!string.IsNullOrWhiteSpace(city))       parts.Add(city.Trim());
            parts.Add("France");

            var query = Uri.EscapeDataString(string.Join(", ", parts));
            var url   = $"{NOMINATIM_BASE_URL}?q={query}&format=json&limit=1";

            var client = httpClientFactory.CreateClient("Nominatim");
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Nominatim a retourné {StatusCode} pour l'adresse : {Query}",
                    response.StatusCode, query);
                return (0, 0);
            }

            var json = await response.Content.ReadAsStringAsync();
            var results = JsonSerializer.Deserialize<JsonElement[]>(json);

            if (results is null || results.Length == 0)
            {
                logger.LogWarning("Aucun résultat de géocodage pour : {Query}", query);
                return (0, 0);
            }

            var lat = double.Parse(results[0].GetProperty("lat").GetString()!,
                System.Globalization.CultureInfo.InvariantCulture);
            var lon = double.Parse(results[0].GetProperty("lon").GetString()!,
                System.Globalization.CultureInfo.InvariantCulture);

            return (lat, lon);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors du géocodage de l'adresse ({Street}, {City}, {PostalCode})",
                street, city, postalCode);
            return (0, 0);
        }
    }
}

