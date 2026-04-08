namespace MDADomain.Dtos;

public class CreateUnavailabilityDto
{
    public required long ListingId { get; init; }
    public required DateTime StartDate { get; init; }
    public required DateTime EndDate { get; init; }
}
