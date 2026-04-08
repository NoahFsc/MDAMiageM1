namespace MDADomain.Dtos;

public class CreateMessageDto
{
    public required long ConversationId { get; init; }
    public required string Content { get; init; }
    public long? BookingId { get; init; }
}
