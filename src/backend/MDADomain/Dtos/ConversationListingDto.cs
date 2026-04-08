namespace MDADomain.Dtos;

public class ConversationListingDto
{
    public required long Id { get; init; }
    public required string Title { get; init; }
    public required UserPublicDto Owner { get; init; }
    public string? PhotoUrl { get; init; }
    public string? OwnerCity { get; init; }
    public required string Status { get; init; }
}
