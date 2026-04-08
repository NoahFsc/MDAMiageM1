namespace MDADomain.Dtos;

public class ConversationDto
{
    public required long Id { get; init; }
    public required ConversationListingDto Listing { get; init; }
    public required UserPublicDto Borrower { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime UpdatedAt { get; init; }
}
