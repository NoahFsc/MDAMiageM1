using MDADomain.Services;
using MDADomain.Dtos;
using Resend;

namespace MDARestAPI.Services;

/// <summary>
/// Implémentation du service d'envoi d'emails via Resend.
/// </summary>
public class ResendEmailService(IResend resend) : IEmailService
{

    /// <summary>
    /// Envoie un email HTML au destinataire indiqué.
    /// </summary>
    /// <param name="request">Données du message à envoyer.</param>
    public async Task SendEmailAsync(ContactRequestDto request)
    {
        var emailMessage = new EmailMessage
        {
            From = "Main dans l'Amiens <mda@devnest.fr>",
            Subject = request.Object,
            HtmlBody = request.Message
        };

        emailMessage.To.Add(request.Email);

        if (request.AttachmentContent != null && request.AttachmentFilename != null)
        {
            emailMessage.Attachments ??= new List<EmailAttachment>();
            emailMessage.Attachments.Add(new EmailAttachment
            {
                Filename = request.AttachmentFilename,
                Content = request.AttachmentContent
            });
        }

        await resend.EmailSendAsync(emailMessage);
    }
}
