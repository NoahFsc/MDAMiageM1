using MDADomain.Entities;

namespace MDADomain.Dtos;

public class DocumentResponseDto
{
    public long Id { get; init; }
    public long UserId { get; init; }
    public string Url { get; init; } = string.Empty;
    public DocumentType Type { get; init; }
    public DocumentStatus Status { get; init; }
    public DateTime UploadedAt { get; init; }
    public string? RejectionReason { get; init; }
}
