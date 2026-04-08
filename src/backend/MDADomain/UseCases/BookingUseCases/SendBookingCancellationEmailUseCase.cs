using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Helpers;
using MDADomain.Services;

namespace MDADomain.UseCases.BookingUseCases;

/// <summary>
/// Use case pour envoyer un email d'information aux deux parties lors de l'annulation d'une réservation.
/// </summary>
public class SendBookingCancellationEmailUseCase(IRepositoryFactory repositoryFactory, IEmailService emailService)
{
    /// <summary>
    /// Envoie un email d'annulation à l'emprunteur et au propriétaire de la réservation.
    /// </summary>
    /// <param name="booking">La réservation annulée.</param>
    /// <param name="cancellerId">Identifiant de l'utilisateur ayant déclenché l'annulation.</param>
    public async Task ExecuteAsync(Booking booking, long cancellerId)
    {
        var listing = await repositoryFactory.ListingRepository().FindAsync(booking.ListingId);
        if (listing == null)
            return;

        var borrower = await repositoryFactory.UserRepository().FindAsync(booking.BorrowerId);
        var owner    = await repositoryFactory.UserRepository().FindAsync(listing.OwnerId);

        bool cancelledByOwner = cancellerId != booking.BorrowerId;

        var infoBoxContent = $"""
            <strong>Prestation :</strong> {listing.Title}<br/>
            <strong>Du :</strong> {booking.StartDate:dd/MM/yyyy}<br/>
            <strong>Au :</strong> {booking.EndDate:dd/MM/yyyy}
            """;

        var tasks = new List<Task>();

        if (borrower != null)
        {
            tasks.Add(emailService.SendEmailAsync(new ContactRequestDto
            {
                Email   = borrower.Email,
                Object  = "Annulation de votre réservation – Main dans l'Amiens",
                Message = EmailTemplateBuilder.Build(
                    pageTitle:      "Annulation de réservation",
                    firstName:      borrower.FirstName,
                    bodyText:       cancelledByOwner
                                        ? "Nous vous informons que le propriétaire a annulé votre réservation."
                                        : "Votre demande d'annulation de réservation a bien été prise en compte.",
                    infoBoxTitle:   "Détails de la réservation annulée",
                    infoBoxContent: infoBoxContent,
                    closingText:    "Si vous avez des questions, n'hésitez pas à nous contacter via la plateforme."
                )
            }));
        }

        if (owner != null)
        {
            tasks.Add(emailService.SendEmailAsync(new ContactRequestDto
            {
                Email   = owner.Email,
                Object  = "Annulation d'une réservation – Main dans l'Amiens",
                Message = EmailTemplateBuilder.Build(
                    pageTitle:      "Annulation de réservation",
                    firstName:      owner.FirstName,
                    bodyText:       cancelledByOwner
                                        ? "Vous avez annulé une réservation sur votre annonce."
                                        : "Nous vous informons que l'emprunteur a annulé sa réservation.",
                    infoBoxTitle:   "Détails de la réservation annulée",
                    infoBoxContent: infoBoxContent,
                    closingText:    "Si vous avez des questions, n'hésitez pas à nous contacter via la plateforme."
                )
            }));
        }

        await Task.WhenAll(tasks);
    }
}
