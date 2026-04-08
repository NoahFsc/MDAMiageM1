using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Helpers;
using MDADomain.Services;

namespace MDADomain.UseCases.UserUseCases;

public class SendResetLinkUseCase(IRepositoryFactory repositoryFactory, IEmailService emailService)
{
    /// <summary>
    /// Génère un token de réinitialisation
    /// et envoie un email avec un lien vers la page de réinitialisation.
    /// </summary>
    public async Task ExecuteAsync(SendResetLinkDto dto, string frontendUrl)
    {
        CheckBusinessRules(dto, frontendUrl);
        var mdaUser = await repositoryFactory.MDAUserRepository().FindByEmailAsync(dto.Email);
        if (mdaUser == null)
            return;

        var token = await repositoryFactory.MDAUserRepository().GeneratePasswordResetTokenAsync(mdaUser);
        var resetLink = $"{frontendUrl}/reset-password?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(dto.Email)}";

        await emailService.SendEmailAsync(new ContactRequestDto
        {
            Email   = mdaUser.User?.Email!,
            Object  = "Réinitialisation de votre mot de passe – Main dans l'Amiens",
            Message = EmailTemplateBuilder.Build(
                pageTitle:       "Réinitialisation du mot de passe",
                firstName:       mdaUser.User?.FirstName!,
                bodyText:        "Nous avons reçu une demande de modification de votre mot de passe. Cliquez sur le bouton ci-dessous pour choisir un nouveau mot de passe.",
                infoBoxContent:  "Ce lien est valable pendant <strong>24 heures</strong>.<br/>Si vous n'êtes pas à l'origine de cette demande, veuillez contacter notre support immédiatement.",
                buttonLabel:     "Choisir un nouveau mot de passe",
                buttonUrl:       resetLink,
                fallbackLinkUrl: resetLink
            )
        });
    }

    private void CheckBusinessRules(SendResetLinkDto dto, string frontendUrl)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(dto.Email);
        ArgumentNullException.ThrowIfNull(frontendUrl);
    }
}
