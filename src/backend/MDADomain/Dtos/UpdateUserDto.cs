using MDADomain.Entities;

namespace MDADomain.Dtos;

public class UpdateUserDto
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Phone { get; init; }
    public string? Street { get; init; }
    public string? City { get; init; }
    public string? PostalCode { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public string? Email { get; init; }

    /// <summary>Modification du statut (réservé aux administrateurs)</summary>
    public UserStatus? Status { get; init; }

}
