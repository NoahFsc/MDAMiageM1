namespace MDADomain.Dtos;

/// <summary>
/// DTO pour une photo
/// </summary>
public class PhotoDto
{
    public long Id { get; init; }
    public required string Url { get; init; }
    public int Index { get; init; }
}

