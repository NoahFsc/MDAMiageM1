namespace MDADomain.Entities;

/// <summary>
/// Représente une photo dans le système
/// </summary>
public class Photo
{
    /// <summary>
    /// Identifiant unique de la photo
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// URL de la photo
    /// </summary>
    public required string Url { get; init; }

    /// <summary>
    /// Index de la photo (ordre d'affichage)
    /// </summary>
    public int Index { get; init; }

    /// <summary>
    /// Identifiant de l'annonce associée (optionnel, car une photo peut être un avatar)
    /// </summary>
    public long? ListingId { get; init; }


    /// <summary>
    /// Identifiant de la réservation associée (optionnel, pour les photos de suivi de prestation)
    /// </summary>
    public long? BookingId { get; init; }
}
