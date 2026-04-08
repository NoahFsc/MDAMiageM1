namespace MDADomain.Entities;

/// <summary>
/// Représente un message envoyé dans une conversation
/// </summary>
public class Message
{
    /// <summary>
    /// Identifiant unique du message
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Conversation à laquelle appartient le message
    /// </summary>
    public required Conversation Conversation { get; set; }

    /// <summary>
    /// Identifiant de la conversation associée au message
    /// </summary>
    public long ConversationId { get; set; }

    /// <summary>
    /// Utilisateur ayant envoyé le message
    /// </summary>
    public required User Sender { get; set; }

    /// <summary>
    /// Identifiant de l'expéditeur du message
    /// </summary>
    public long SenderId { get; set; }

    /// <summary>
    /// Contenu du message
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Date d'envoi du message
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Indique si le message a été lu
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// Réservation associée au message (optionnelle)
    /// </summary>
    public Booking? Booking { get; set; }

    /// <summary>
    /// Identifiant de la réservation associée au message
    /// </summary>
    public long? BookingId { get; set; }
}
