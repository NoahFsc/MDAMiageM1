using MDADomain.Entities;

namespace MDADomain.Dtos;

public class UserAccountDto
{
    public long Id { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? Phone { get; init; }
    public string? Street { get; init; }
    public string? City { get; init; }
    public string? PostalCode { get; init; }
    public required UserStatus Status { get; init; }
    public string? AvatarPhotoUrl { get; init; }
    public double? Longitude { get; init; }
    public double? Latitude { get; init; }
    public double? AverageRating { get; init; }
    public DateTime? CreatedAt { get; init; }
}
