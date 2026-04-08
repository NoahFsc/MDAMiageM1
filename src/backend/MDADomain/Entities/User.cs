namespace MDADomain.Entities;

/// <summary>
/// Représente un utilisateur dans le système
/// </summary>
public class User
{
    /// <summary>
    /// Identifiant unique de l'utilisateur
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Nom d'utilisateur unique
    /// </summary>
    public required string Username { get; init; }

    /// <summary>
    /// Adresse email unique
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Prénom de l'utilisateur
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// Nom de famille de l'utilisateur
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// Numéro de téléphone
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Rue de l'adresse
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// Ville de l'adresse
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Code postal
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// Statut du compte utilisateur
    /// </summary>
    public UserStatus Status { get; set; } = UserStatus.PENDING;

    // Navigation properties
    /// <summary>
    /// Identifiant de la photo d'avatar (optionnel)
    /// </summary>
    public long? AvatarPhotoId { get; set; }

    /// <summary>
    /// Photo d'avatar de l'utilisateur
    /// </summary>
    public Photo? AvatarPhoto { get; set; }

    /// <summary>
    /// Longitude de l'adresse
    /// </summary>
    public double? Longitude { get; set; }

    /// <summary>
    /// Latitude de l'adresse
    /// </summary>
    public double? Latitude { get; set; }

    /// <summary>
    /// Date de création de l'utilisateur
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Indique si l'utilisateur possède les droits administrateur
    /// </summary>
    public bool IsAdmin { get; init; } = false;

    /// <summary>
    /// Motif de suppression du compte (renseigné par l'administrateur)
    /// </summary>
    public string? DeletionReason { get; set; }
}
