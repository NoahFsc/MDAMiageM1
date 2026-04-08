namespace MDADomain.Dtos;

/// <summary>
/// Requête de contact pour l'envoi d'un email.
/// </summary>
public class ContactRequestDto
{
    /// <summary>
    /// Adresse email du destinataire.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Objet de l'email.
    /// </summary>
    public required string Object { get; set; }

    /// <summary>
    /// Corps du message.
    /// </summary>
    public required string Message { get; set; }

    /// <summary>
    /// Contenu binaire de la pièce jointe (optionnel).
    /// </summary>
    public byte[]? AttachmentContent { get; set; }

    /// <summary>
    /// Nom de fichier de la pièce jointe (optionnel).
    /// </summary>
    public string? AttachmentFilename { get; set; }
}
