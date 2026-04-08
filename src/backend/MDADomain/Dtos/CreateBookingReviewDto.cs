namespace MDADomain.Dtos;

public class CreateBookingReviewDto
{
    public required int Note { get; init; }
    public string? Comment { get; init; }
}

