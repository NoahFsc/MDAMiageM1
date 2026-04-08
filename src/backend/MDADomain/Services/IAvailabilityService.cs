namespace MDADomain.Services;

/// <summary>
/// Service de gestion de la disponibilité des annonces
/// </summary>
public interface IAvailabilityService
{
    /// <summary>
    /// Vérifie si un créneau horaire est disponible pour une annonce donnée
    /// </summary>
    /// <param name="listingId">Identifiant de l'annonce</param>
    /// <param name="startDate">Date de début du créneau à vérifier</param>
    /// <param name="endDate">Date de fin du créneau à vérifier</param>
    /// <returns>True si le créneau est libre, False s'il est occupé</returns>
    Task<bool> IsTimeSlotAvailableAsync(long listingId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// Récupère les jours indisponibles pour une annonce sur une période donnée
    /// </summary>
    /// <param name="listingId">Identifiant de l'annonce</param>
    /// <param name="startDate">Date de début de la période</param>
    /// <param name="endDate">Date de fin de la période</param>
    /// <returns>Liste des dates (jours) indisponibles</returns>
    Task<List<DateTime>> GetUnavailableDatesAsync(long listingId, DateTime startDate, DateTime endDate);
}
