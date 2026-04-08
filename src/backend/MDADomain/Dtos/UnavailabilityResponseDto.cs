namespace MDADomain.Dtos;

public class UnavailabilityResponseDto
{
    public long Id { get; init; }
    public long ListingId { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
}
