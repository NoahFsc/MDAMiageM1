using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.BookingUseCases;
using MDARestAPI.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace MDARestAPI.Controllers;

[Route("api/bookings")]
[ApiController]
[Authorize]
public class BookingController(
    IRepositoryFactory repositoryFactory,
    IJwtService jwtService,
    IAvailabilityService availabilityService,
    IImageService imageService,
    IEmailService emailService,
    IHubContext<ChatHub> hubContext) : ControllerBase
{
    private static BookingResponseDto MapToDto(Booking booking) => new()
    {
        Id = booking.Id,
        BorrowerId = booking.BorrowerId,
        ListingId = booking.ListingId,
        CreatedAt = booking.CreatedAt,
        StartDate = booking.StartDate,
        EndDate = booking.EndDate,
        Status = booking.Status,
        Note = booking.Note,
        ReviewDate = booking.ReviewDate,
        Comment = booking.Comment
    };

    /// <summary>
    /// Créer une nouvelle réservation
    /// </summary>
    /// <param name="dto">Données de la réservation : identifiant de conversation, dates de début et de fin</param>
    /// <returns>Réservation créée</returns>
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();
            var bookingBorrowerId = dto.BorrowerId ?? currentUserId;
            var messageSenderId = dto.BorrowerId.HasValue && dto.BorrowerId.Value != currentUserId
                ? currentUserId
                : (long?)null;

            var uc = new CreateBookingUseCase(repositoryFactory, availabilityService);
            var (booking, bookingMessage) = await uc.ExecuteAsync(bookingBorrowerId, dto, messageSenderId);

            // Diffuser le message de transition en temps réel via SignalR
            var msgDto = new MessageDto
            {
                Id = bookingMessage.Id,
                ConversationId = bookingMessage.ConversationId,
                SenderId = bookingMessage.SenderId,
                Content = bookingMessage.Content,
                CreatedAt = bookingMessage.CreatedAt,
                IsRead = bookingMessage.IsRead,
                BookingId = bookingMessage.BookingId
            };
            await hubContext.Clients
                .Group(bookingMessage.ConversationId.ToString())
                .SendAsync("ReceiveMessage", msgDto);

            return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, MapToDto(booking));
        }
        catch (Exception e) when (e is UserNotFoundException or ConversationNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (TimeSlotUnavailableException e)
        {
            return Conflict(new { message = e.Message });
        }
        catch (Exception e) when (e is SelfBookingException or ArgumentException)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Récupérer une réservation par son identifiant
    /// </summary>
    /// <param name="id">Identifiant de la réservation</param>
    /// <returns>Détails de la réservation</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingById([FromRoute] long id)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();
            var uc = new GetBookingByIdUseCase(repositoryFactory);
            var booking = await uc.ExecuteAsync(id, currentUserId);

            return Ok(MapToDto(booking));
        }
        catch (Exception e) when (e is UserNotFoundException or BookingNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedBookingAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
    }

    /// <summary>
    /// Récupérer les photos associées à une réservation
    /// </summary>
    /// <param name="id">Identifiant de la réservation</param>
    /// <returns>Liste des photos (état initial et état de retour)</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpGet("{id}/photos")]
    public async Task<IActionResult> GetBookingPhotos([FromRoute] long id)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new GetBookingPhotosUseCase(repositoryFactory);
            var photos = await uc.ExecuteAsync(id, currentUserId);

            var photoDtos = photos.Select(p => new PhotoDto
            {
                Id = p.Id,
                Url = p.Url,
                Index = p.Index
            }).ToList();

            return Ok(photoDtos);
        }
        catch (Exception e) when (e is UserNotFoundException or BookingNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedBookingAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
    }

    /// <summary>
    /// Mettre à jour le statut d'une réservation
    /// </summary>
    /// <param name="id">Identifiant de la réservation</param>
    /// <param name="dto">Nouveau statut (ACCEPTED, STARTED, FINISHED, CANCELED)</param>
    /// <param name="photos">Photos optionnelles à joindre lors du passage en STARTED ou FINISHED</param>
    /// <returns>Réservation mise à jour</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpPatch("{id}/status")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateBookingStatus([FromRoute] long id, [FromForm] UpdateBookingStatusDto dto, [FromForm] IFormFile[]? photos)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new UpdateBookingStatusUseCase(repositoryFactory, imageService);
            var (booking, transitionMessage) = await uc.ExecuteAsync(id, currentUserId, dto.Status, photos);

            if (dto.Status == BookingStatus.CANCELED)
            {
                var emailUc = new SendBookingCancellationEmailUseCase(repositoryFactory, emailService);
                await emailUc.ExecuteAsync(booking, currentUserId);
            }

            // Diffuser le message de transition en temps réel via SignalR
            var msgDto = new MessageDto
            {
                Id = transitionMessage.Id,
                ConversationId = transitionMessage.ConversationId,
                SenderId = transitionMessage.SenderId,
                Content = transitionMessage.Content,
                CreatedAt = transitionMessage.CreatedAt,
                IsRead = transitionMessage.IsRead,
                BookingId = transitionMessage.BookingId
            };
            await hubContext.Clients
                .Group(transitionMessage.ConversationId.ToString())
                .SendAsync("ReceiveMessage", msgDto);

            return Ok(MapToDto(booking));
        }
        catch (Exception e) when (e is UserNotFoundException or BookingNotFoundException or ConversationNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedBookingAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
        catch (Exception e) when (e is InvalidBookingStatusTransitionException or MissingBookingPhotosException)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Créer une review pour une réservation terminée
    /// </summary>
    /// <param name="id">Identifiant de la réservation (doit être au statut FINISHED)</param>
    /// <param name="dto">Note (1-5) et commentaire</param>
    /// <returns>Réservation mise à jour avec la note et le commentaire</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [HttpPost("{id}/review")]
    public async Task<IActionResult> CreateBookingReview([FromRoute] long id, [FromBody] CreateBookingReviewDto dto)
    {
        try
        {
            var currentUserId = jwtService.GetCurrentUserId();

            var uc = new AddBookingReviewUseCase(repositoryFactory);
            var booking = await uc.ExecuteAsync(id, currentUserId, dto.Note, dto.Comment!);

            return Ok(new { booking.Id, booking.Note, booking.Comment, booking.ReviewDate });
        }
        catch (Exception e) when (e is UserNotFoundException or BookingNotFoundException or ConversationNotFoundException)
        {
            return NotFound(new { message = e.Message });
        }
        catch (UnauthorizedBookingAccessException e)
        {
            return StatusCode(403, new { message = e.Message });
        }
        catch (Exception e) when (e is BookingNotFinishedException or BookingAlreadyReviewedException
                                      or BookingNoteOutOfRangeException or BookingCommentEmptyException)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Récupérer les reviews d'un utilisateur
    /// </summary>
    /// <param name="id">Identifiant de l'utilisateur dont on veut voir les avis reçus</param>
    /// <returns>Liste des avis avec note, commentaire, date et emprunteur</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpGet("users/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetUserReviews([FromRoute] long id)
    {
        try
        {
            var uc = new GetUserReviewsUseCase(repositoryFactory);
            var bookings = await uc.ExecuteAsync(id);

            var borrowerIds = bookings.Select(b => b.BorrowerId).Distinct().ToList();
            var borrowers = await repositoryFactory.UserRepository().FindByConditionAsync(u => borrowerIds.Contains(u.Id));
            var borrowerMap = borrowers.ToDictionary(u => u.Id);

            var reviews = bookings
                .Where(b => b.Note.HasValue)
                .Select(b =>
                {
                    borrowerMap.TryGetValue(b.BorrowerId, out var borrower);
                    return new
                    {
                        BookingId = b.Id,
                        Note = b.Note,
                        Comment = b.Comment,
                        ReviewDate = b.ReviewDate,
                        ListingId = b.ListingId,
                        BorrowerId = b.BorrowerId,
                        Borrower = borrower == null ? null : new
                        {
                            Username = borrower.Username,
                            AvatarPhotoUrl = borrower.AvatarPhoto?.Url
                        }
                    };
                })
                .ToList();

            return Ok(reviews);
        }
        catch (UserNotFoundException e)
        {
            return NotFound(new { message = e.Message });
        }
    }

}
