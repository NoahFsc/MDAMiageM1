namespace MDADomain.Dtos;

public class UserProfileDto
{
    public long Id { get; init; }
    public required string Username { get; init; }
    public string? AvatarPhotoUrl { get; init; }
    public double? AverageRating { get; init; }
}
