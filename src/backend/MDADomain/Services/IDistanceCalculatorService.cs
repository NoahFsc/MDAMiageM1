using MDADomain.Entities;

namespace MDADomain.Services;

/// <summary>
/// Service de calcul de distance entre deux utilisateurs (formule de Haversine)
/// </summary>
public interface IDistanceCalculatorService
{
    /// <summary>
    /// Calcule la distance en kilomètres entre deux coordonnées géographiques
    /// en utilisant la formule de Haversine.
    /// </summary>
    /// <param name="lat1">Latitude du premier point (degrés décimaux)</param>
    /// <param name="lon1">Longitude du premier point (degrés décimaux)</param>
    /// <param name="lat2">Latitude du second point (degrés décimaux)</param>
    /// <param name="lon2">Longitude du second point (degrés décimaux)</param>
    /// <returns>Distance en kilomètres</returns>
    double CalculateDistance(double lat1, double lon1, double lat2, double lon2);

    /// <summary>
    /// Calcule la distance en kilomètres entre l'utilisateur connecté
    /// et le propriétaire de l'annonce.
    /// </summary>
    /// <param name="currentUser">L'utilisateur connecté</param>
    /// <param name="listingOwner">Le propriétaire de l'annonce</param>
    /// <returns>
    /// Distance en kilomètres, ou null si l'une des deux localisations est absente.
    /// </returns>
    double? CalculateDistanceBetweenUsers(User currentUser, User listingOwner);
}
