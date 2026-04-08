namespace MDADomain.Services;

using MDADomain.Dtos;

/// <summary>
/// Service d'envoi d'emails transactionnels.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Envoie un email au format HTML.
    /// </summary>
    /// <param name="request">Données du message à envoyer.</param>
    Task SendEmailAsync(ContactRequestDto request);
}
