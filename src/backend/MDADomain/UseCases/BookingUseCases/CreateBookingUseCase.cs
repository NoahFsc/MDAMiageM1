using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;

namespace MDADomain.UseCases.BookingUseCases;

public class CreateBookingUseCase(IRepositoryFactory repositoryFactory, IAvailabilityService? availabilityService = null)
{
    public async Task<(Booking booking, Message bookingMessage)> ExecuteAsync(long borrowerId, CreateBookingDto dto, long? messageSenderId = null)
    {
        var conversation = await repositoryFactory.ConversationRepository().FindAsync(dto.ConversationId);
        var borrower = await repositoryFactory.UserRepository().FindAsync(borrowerId);

        await CheckBusinessRulesAsync(conversation, borrower, borrowerId, dto);

        var booking = new Booking
        {
            Borrower = borrower!,
            BorrowerId = borrowerId,
            Listing = conversation!.Listing,
            ListingId = conversation.ListingId,
            CreatedAt = dto.CreatedAt ?? DateTime.UtcNow,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status ?? BookingStatus.PENDING
        };

        IBookingRepository bookingRepository = repositoryFactory.BookingRepository();
        Booking createdBooking = await bookingRepository.CreateAsync(booking);

        // Créer le message associé à la réservation dans la conversation
        var effectiveSenderId = messageSenderId ?? borrowerId;
        var message = new Message
        {
            ConversationId = dto.ConversationId,
            Conversation = null!,
            SenderId = effectiveSenderId,
            Sender = null!,
            Content = $"Demande de réservation du {dto.StartDate:dd/MM/yyyy} au {dto.EndDate:dd/MM/yyyy}",
            CreatedAt = dto.CreatedAt ?? DateTime.UtcNow,
            IsRead = false,
            Booking = createdBooking
        };

        IMessageRepository messageRepository = repositoryFactory.MessageRepository();
        await messageRepository.CreateAsync(message);

        // Mettre à jour la date de dernière activité de la conversation
        conversation!.UpdatedAt = dto.CreatedAt ?? DateTime.UtcNow;
        await repositoryFactory.ConversationRepository().UpdateAsync(conversation);

        await repositoryFactory.SaveChangesAsync();
        return (createdBooking, message);
    }

    private async Task CheckBusinessRulesAsync(Conversation? conversation, User? borrower, long borrowerId, CreateBookingDto dto)
    {
        if (borrowerId <= 0 || borrower == null)
        {
            throw new UserNotFoundException();
        }

        if (conversation == null)
        {
            throw new ConversationNotFoundException();
        }

        if (conversation.Listing.OwnerId == borrowerId)
        {
            throw new SelfBookingException();
        }

        if (dto.StartDate.Date < DateTime.UtcNow.Date)
        {
            throw new ArgumentException("La date de début ne peut pas être dans le passé.");
        }

        if (dto.StartDate >= dto.EndDate)
        {
            throw new ArgumentException("La date de début doit être antérieure à la date de fin.");
        }

        if (availabilityService != null)
        {
            bool isAvailable = await availabilityService.IsTimeSlotAvailableAsync(
            conversation.ListingId, dto.StartDate, dto.EndDate);

            if (!isAvailable)
            {
                throw new TimeSlotUnavailableException();
            }
        }
    }
}
