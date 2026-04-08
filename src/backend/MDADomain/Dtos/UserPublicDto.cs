namespace MDADomain.Dtos;

/// <summary>
/// DTO pour les informations publiques d'un utilisateur (sans données sensibles)
/// </summary>
public class UserPublicDto
{
    public long Id { get; init; }
    public required string Username { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? AvatarPhotoUrl { get; init; }
    public string? Phone { get; init; }
    public double? Longitude { get; init; }
    public double? Latitude { get; init; }
    public string? City { get; init; }
    public DateTime? CreatedAt { get; init; }
    public double? AverageRating { get; init; }
}

