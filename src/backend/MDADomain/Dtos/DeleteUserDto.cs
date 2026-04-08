namespace MDADomain.Dtos;

public class DeleteUserDto
{
    public string Password { get; init; } = string.Empty;

    /// <summary>Motif de suppression (utilisé par l'administrateur)</summary>
    public string? Reason { get; init; }
}
