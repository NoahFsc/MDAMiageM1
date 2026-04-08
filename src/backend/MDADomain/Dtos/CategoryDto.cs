namespace MDADomain.Dtos;

/// <summary>
/// DTO pour une catégorie
/// </summary>
public class CategoryDto
{
    public long Id { get; init; }
    public required string Label { get; init; }
    public int ListingCount { get; init; }
}

