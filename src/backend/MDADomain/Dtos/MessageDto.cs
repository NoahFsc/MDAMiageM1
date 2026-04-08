namespace MDADomain.Dtos;

public class MessageDto
{
    public required long Id { get; init; }
    public required long ConversationId { get; init; }
    public required long SenderId { get; init; }
    public required string Content { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required bool IsRead { get; init; }
    public long? BookingId { get; init; }
}
