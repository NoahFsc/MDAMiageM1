using MDADomain.Entities;
using MDADomain.Services;

namespace MDARestAPI.Services;

/// <summary>
/// Implémentation du service de calcul de distance basé sur la formule de Haversine.
/// </summary>
public class DistanceCalculatorService : IDistanceCalculatorService
{
    /// <summary>
    /// Rayon moyen de la Terre en kilomètres.
    /// </summary>
    private const double EARTH_RADIUS_KM = 6371.0;

    public double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Conversion des degrés en radians
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var radLat1 = ToRadians(lat1);
        var radLat2 = ToRadians(lat2);

        // Formule de Haversine
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(radLat1) * Math.Cos(radLat2)
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EARTH_RADIUS_KM * c;
    }

    public double? CalculateDistanceBetweenUsers(User currentUser, User listingOwner)
    {
        if (currentUser.Latitude is null || currentUser.Longitude is null
         || listingOwner.Latitude is null || listingOwner.Longitude is null)
        {
            return null;
        }

        return CalculateDistance(
            currentUser.Latitude.Value,
            currentUser.Longitude.Value,
            listingOwner.Latitude.Value,
            listingOwner.Longitude.Value
        );
    }

    /// <summary>
    /// Convertit un angle en degrés en radians.
    /// </summary>
    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
