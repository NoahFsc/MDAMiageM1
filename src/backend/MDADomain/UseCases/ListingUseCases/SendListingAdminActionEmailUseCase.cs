using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Helpers;
using MDADomain.Services;

namespace MDADomain.UseCases.ListingUseCases;

public enum ListingAdminAction { UPDATED, DELETED }

/// <summary>
/// Use case pour notifier le propriétaire d'une annonce par email
/// lorsqu'un administrateur modifie ou supprime son annonce.
/// </summary>
public class SendListingAdminActionEmailUseCase(IRepositoryFactory repositoryFactory, IEmailService emailService)
{
    /// <summary>
    /// Envoie un email d'information au propriétaire de l'annonce.
    /// </summary>
    /// <param name="listing">L'annonce concernée.</param>
    /// <param name="action">Action réalisée par l'admin (Updated ou Deleted).</param>
    /// <param name="reason">Motif de la suppression (uniquement pour l'action Deleted).</param>
    public async Task ExecuteAsync(Listing listing, ListingAdminAction action, string? reason = null)
    {
        var owner = await repositoryFactory.UserRepository().FindAsync(listing.OwnerId);
        if (owner == null)
            return;

        var infoBoxContent = $"<strong>Titre :</strong> {listing.Title}";
        if (action == ListingAdminAction.DELETED && !string.IsNullOrWhiteSpace(reason))
            infoBoxContent += $"<br><strong>Motif :</strong> {reason}";

        await emailService.SendEmailAsync(new ContactRequestDto
        {
            Email   = owner.Email,
            Object  = action == ListingAdminAction.UPDATED
                          ? "Modification de votre annonce – Main dans l'Amiens"
                          : "Suppression de votre annonce – Main dans l'Amiens",
            Message = EmailTemplateBuilder.Build(
                pageTitle:      action == ListingAdminAction.UPDATED
                                    ? "Modification de votre annonce"
                                    : "Suppression de votre annonce",
                firstName:      owner.FirstName,
                bodyText:       action == ListingAdminAction.UPDATED
                                    ? "Un administrateur a apporté des modifications à votre annonce."
                                    : "Un administrateur a supprimé votre annonce de la plateforme.",
                infoBoxTitle:   "Annonce concernée",
                infoBoxContent: infoBoxContent,
                closingText:    "Si vous pensez qu'il s'agit d'une erreur ou si vous avez des questions, n'hésitez pas à contacter notre équipe via la plateforme."
            )
        });
    }
}
