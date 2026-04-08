namespace MDADomain.Dtos;

public class UpdateUnavailabilityDto
{
    public required DateTime StartDate { get; init; }
    public required DateTime EndDate { get; init; }
}
