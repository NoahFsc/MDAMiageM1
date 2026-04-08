namespace MDADomain.Services;

/// <summary>
/// Service de géocodage : convertit une adresse postale en coordonnées GPS.
/// </summary>
public interface IGeoCodingService
{
    /// <summary>
    /// Géocode une adresse et retourne ses coordonnées (latitude, longitude).
    /// Retourne (0, 0) si l'adresse est introuvable ou si le service est indisponible.
    /// </summary>
    /// <param name="street">Rue (optionnel)</param>
    /// <param name="city">Ville (optionnel)</param>
    /// <param name="postalCode">Code postal (optionnel)</param>
    /// <returns>Tuple (Latitude, Longitude)</returns>
    Task<(double Latitude, double Longitude)> GeocodeAsync(string? street, string? city, string? postalCode);
}

