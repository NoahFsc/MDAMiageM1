namespace MDADomain.Dtos;

public class UpdatePasswordDto
{
    /// <summary>
    /// Adresse email de l'utilisateur concerné.
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// Token de réinitialisation reçu par email.
    /// </summary>
    public string Token { get; set; } = null!;

    /// <summary>
    /// Nouveau mot de passe que l'utilisateur souhaite utiliser.
    /// </summary>
    public string NewPassword { get; set; } = null!;

    /// <summary>
    /// Confirmation du nouveau mot de passe pour éviter les erreurs de saisie.
    /// </summary>
    public string ConfirmPassword { get; set; } = null!;
}
