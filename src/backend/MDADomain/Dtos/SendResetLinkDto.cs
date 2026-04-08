namespace MDADomain.Dtos;

/// <summary>
/// DTO pour la mise à jour du mot de passe d'un utilisateur.
/// </summary>
public class SendResetLinkDto
{
    /// <summary>
    /// L'email de l'utilisateur qui veut mettre à jour son mot de passe.
    /// </summary>
    public string Email { get; set; } = null!;
}
