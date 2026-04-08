using MDADomain.Dtos;
using MDADomain.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

public record ContactFormInput(string Motif, string Message, IFormFile? Attachment);

[Route("api/contact")]
[ApiController]
public class ContactController(IEmailService emailService) : ControllerBase
{
    /// <summary>
    /// Envoyer un message de contact à l'équipe MDA
    /// </summary>
    /// <param name="input">Motif du contact, corps du message et pièce jointe optionnelle</param>
    /// <returns>Confirmation d'envoi</returns>
    [ProducesResponseType(200)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Send([FromForm] ContactFormInput input)
    {
        byte[]? attachmentBytes = null;
        if (input.Attachment != null)
        {
            using var ms = new MemoryStream();
            await input.Attachment.CopyToAsync(ms);
            attachmentBytes = ms.ToArray();
        }

        await emailService.SendEmailAsync(new ContactRequestDto
        {
            Email = "mda@devnest.fr",
            Object = $"[Contact] {input.Motif}",
            Message = input.Message,
            AttachmentContent = attachmentBytes,
            AttachmentFilename = input.Attachment?.FileName
        });

        return Ok();
    }
}
