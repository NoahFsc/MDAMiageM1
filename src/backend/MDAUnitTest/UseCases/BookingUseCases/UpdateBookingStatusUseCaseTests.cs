using System.Linq.Expressions;
using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.BookingUseCases;
using Microsoft.AspNetCore.Http;
using Moq;

namespace MDAUnitTest.UseCases.BookingUseCases;

[TestFixture]
public class UpdateBookingStatusUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;
    private Mock<IMessageRepository> _messageRepositoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IPhotoRepository> _photoRepositoryMock;
    private Mock<IImageService> _imageServiceMock;

    private static readonly User _borrower = new()
    {
        Id = 1,
        Username = "borrower",
        Email = "borrower@example.com",
        FirstName = "John",
        LastName = "Doe",
        Status = UserStatus.PENDING
    };

    private static readonly User _owner = new()
    {
        Id = 2,
        Username = "owner",
        Email = "owner@example.com",
        FirstName = "Jane",
        LastName = "Smith",
        Status = UserStatus.PENDING
    };

    private static readonly Category _category = new()
    {
        Id = 1,
        Label = "Outils"
    };

    private static readonly Listing _listing = new()
    {
        Id = 1,
        Title = "Perceuse",
        Details = "Perceuse sans fil",
        Owner = _owner,
        OwnerId = 2,
        Category = _category,
        CategoryId = 1,
        CreatedAt = DateTime.UtcNow,
        Status = ListingStatus.ACTIVE,
        Type = ListingType.CLASSIC,
        Depots = [DepotType.HOME],
        Timeslots = [TimeslotType.WEEKEND]
    };

    private static readonly Conversation _conversation = new()
    {
        Id = 1,
        Listing = _listing,
        ListingId = 1,
        Borrower = _borrower,
        BorrowerId = 1,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    private Booking CreateBookingWithStatus(BookingStatus status) => new()
    {
        Id = 1,
        Borrower = _borrower,
        BorrowerId = _borrower.Id,
        Listing = _listing,
        ListingId = _listing.Id,
        CreatedAt = DateTime.UtcNow,
        StartDate = new DateTime(2026, 3, 1),
        EndDate = new DateTime(2026, 3, 5),
        Status = status
    };

    private static readonly Message _bookingMessage = new()
    {
        Id = 1,
        ConversationId = 1,
        Conversation = _conversation,
        SenderId = 1,
        Sender = _borrower,
        Content = "Demande de réservation",
        CreatedAt = DateTime.UtcNow,
        IsRead = false,
        BookingId = 1
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _photoRepositoryMock = new Mock<IPhotoRepository>();
        _imageServiceMock = new Mock<IImageService>();

        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MessageRepository()).Returns(_messageRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.PhotoRepository()).Returns(_photoRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        _imageServiceMock.Setup(s => s.UploadImageAsync(It.IsAny<IFormFile>()))
            .ReturnsAsync("https://storage.example.com/photo.jpg");
        _photoRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Photo>()))
            .ReturnsAsync((Photo p) => p);
    }

    private void SetupValidScenario(Booking booking, long userId)
    {
        _bookingRepositoryMock.Setup(r => r.FindAsync(booking.Id))
            .ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(userId == _owner.Id ? _owner : _borrower);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(new List<Message> { _bookingMessage });
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>()))
            .Returns(Task.CompletedTask);
    }

    private UpdateBookingStatusUseCase CreateUseCase() =>
        new(_repositoryFactoryMock.Object, _imageServiceMock.Object);

    private static IFormFile[] CreateMockPhotos(int count = 2)
    {
        var photos = new IFormFile[count];
        for (int i = 0; i < count; i++)
        {
            var mock = new Mock<IFormFile>();
            mock.Setup(f => f.FileName).Returns($"photo{i}.jpg");
            mock.Setup(f => f.Length).Returns(1024);
            photos[i] = mock.Object;
        }
        return photos;
    }

    // --- Transitions valides (sans photos) ---

    [Test]
    public async Task ExecuteAsync_OwnerConfirmsPending_ReturnsConfirmedBooking()
    {
        var booking = CreateBookingWithStatus(BookingStatus.PENDING);
        SetupValidScenario(booking, _owner.Id);

        var result = await CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED);

        Assert.That(result.booking.Status, Is.EqualTo(BookingStatus.CONFIRMED));
    }

    [Test]
    public async Task ExecuteAsync_OwnerRefusesPending_ReturnsRefusedBooking()
    {
        var booking = CreateBookingWithStatus(BookingStatus.PENDING);
        SetupValidScenario(booking, _owner.Id);

        var result = await CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.REFUSED);

        Assert.That(result.booking.Status, Is.EqualTo(BookingStatus.REFUSED));
    }

    [Test]
    public async Task ExecuteAsync_BorrowerCancelsPending_ReturnsCanceledBooking()
    {
        var booking = CreateBookingWithStatus(BookingStatus.PENDING);
        SetupValidScenario(booking, _borrower.Id);

        var result = await CreateUseCase().ExecuteAsync(booking.Id, _borrower.Id, BookingStatus.CANCELED);

        Assert.That(result.booking.Status, Is.EqualTo(BookingStatus.CANCELED));
    }

    [Test]
    public async Task ExecuteAsync_BorrowerCancelsConfirmed_ReturnsCanceledBooking()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CONFIRMED);
        SetupValidScenario(booking, _borrower.Id);

        var result = await CreateUseCase().ExecuteAsync(booking.Id, _borrower.Id, BookingStatus.CANCELED);

        Assert.That(result.booking.Status, Is.EqualTo(BookingStatus.CANCELED));
    }

    // --- Transitions avec photos (suivi de prestation) ---

    [Test]
    public async Task ExecuteAsync_ConfirmedPhotoRequiredToConfirmedPhotoSent_WithPhotos_ReturnsConfirmedPhotoSentBooking()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CONFIRMED_PHOTO_REQUIRED);
        SetupValidScenario(booking, _owner.Id);
        var photos = CreateMockPhotos();

        var result = await CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED_PHOTO_SENT, photos);

        Assert.That(result.booking.Status, Is.EqualTo(BookingStatus.CONFIRMED_PHOTO_SENT));
    }

    [Test]
    public async Task ExecuteAsync_ConfirmedPhotoRequiredToConfirmedPhotoSent_UploadsAndSavesPhotos()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CONFIRMED_PHOTO_REQUIRED);
        SetupValidScenario(booking, _owner.Id);
        var photos = CreateMockPhotos(3);

        await CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED_PHOTO_SENT, photos);

        _imageServiceMock.Verify(s => s.UploadImageAsync(It.IsAny<IFormFile>()), Times.Exactly(3));
        _photoRepositoryMock.Verify(r => r.CreateAsync(It.Is<Photo>(p => p.BookingId == booking.Id)), Times.Exactly(3));
    }

    [Test]
    public async Task ExecuteAsync_InProgressPhotoRequiredToInProgressPhotoSent_WithPhotos_ReturnsInProgressPhotoSentBooking()
    {
        var booking = CreateBookingWithStatus(BookingStatus.IN_PROGRESS_PHOTO_REQUIRED);
        SetupValidScenario(booking, _borrower.Id);
        var photos = CreateMockPhotos();

        var result = await CreateUseCase().ExecuteAsync(booking.Id, _borrower.Id, BookingStatus.IN_PROGRESS_PHOTO_SENT, photos);

        Assert.That(result.booking.Status, Is.EqualTo(BookingStatus.IN_PROGRESS_PHOTO_SENT));
    }

    [Test]
    public async Task ExecuteAsync_InProgressPhotoSentToFinished_ReturnsFinishedBooking()
    {
        var booking = CreateBookingWithStatus(BookingStatus.IN_PROGRESS_PHOTO_SENT);
        SetupValidScenario(booking, _owner.Id);

        var result = await CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.FINISHED);

        Assert.That(result.booking.Status, Is.EqualTo(BookingStatus.FINISHED));
    }

    // --- Photos manquantes ---

    [Test]
    public void ExecuteAsync_ConfirmedPhotoRequiredToConfirmedPhotoSent_WithoutPhotos_ThrowsMissingBookingPhotosException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CONFIRMED_PHOTO_REQUIRED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<MissingBookingPhotosException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED_PHOTO_SENT));
    }

    [Test]
    public void ExecuteAsync_ConfirmedPhotoRequiredToConfirmedPhotoSent_WithEmptyPhotos_ThrowsMissingBookingPhotosException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CONFIRMED_PHOTO_REQUIRED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<MissingBookingPhotosException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED_PHOTO_SENT, []));
    }

    [Test]
    public void ExecuteAsync_InProgressPhotoRequiredToInProgressPhotoSent_WithoutPhotos_ThrowsMissingBookingPhotosException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.IN_PROGRESS_PHOTO_REQUIRED);
        SetupValidScenario(booking, _borrower.Id);

        Assert.ThrowsAsync<MissingBookingPhotosException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _borrower.Id, BookingStatus.IN_PROGRESS_PHOTO_SENT));
    }

    // --- Transitions invalides ---

    [Test]
    public void ExecuteAsync_BorrowerTriesToConfirm_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.PENDING);
        SetupValidScenario(booking, _borrower.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _borrower.Id, BookingStatus.CONFIRMED));
    }

    [Test]
    public void ExecuteAsync_BorrowerTriesToRefuse_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.PENDING);
        SetupValidScenario(booking, _borrower.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _borrower.Id, BookingStatus.REFUSED));
    }

    [Test]
    public void ExecuteAsync_OwnerTriesToCancel_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.PENDING);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CANCELED));
    }

    [Test]
    public void ExecuteAsync_OwnerTriesToStartInProgress_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CONFIRMED_PHOTO_REQUIRED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.IN_PROGRESS, CreateMockPhotos()));
    }

    [Test]
    public void ExecuteAsync_OwnerTriesToSendInProgressPhoto_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.IN_PROGRESS_PHOTO_REQUIRED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.IN_PROGRESS_PHOTO_SENT, CreateMockPhotos()));
    }

    [Test]
    public void ExecuteAsync_BorrowerTriesToFinish_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.IN_PROGRESS_PHOTO_SENT);
        SetupValidScenario(booking, _borrower.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _borrower.Id, BookingStatus.FINISHED));
    }

    [Test]
    public void ExecuteAsync_ConfirmedToConfirmed_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CONFIRMED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED));
    }

    [Test]
    public void ExecuteAsync_OwnerTriesToRefuseConfirmed_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CONFIRMED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.REFUSED));
    }

    [Test]
    public void ExecuteAsync_RefusedToConfirmed_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.REFUSED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED));
    }

    [Test]
    public void ExecuteAsync_CanceledToConfirmed_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.CANCELED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED));
    }

    [Test]
    public void ExecuteAsync_FinishedToCanceled_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.FINISHED);
        SetupValidScenario(booking, _borrower.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _borrower.Id, BookingStatus.CANCELED));
    }

    [Test]
    public void ExecuteAsync_FinishedToConfirmed_ThrowsInvalidBookingStatusTransitionException()
    {
        var booking = CreateBookingWithStatus(BookingStatus.FINISHED);
        SetupValidScenario(booking, _owner.Id);

        Assert.ThrowsAsync<InvalidBookingStatusTransitionException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED));
    }

    // --- Vérifications des appels ---

    [Test]
    public async Task ExecuteAsync_ValidTransition_CallsUpdateAndSaveChanges()
    {
        var booking = CreateBookingWithStatus(BookingStatus.PENDING);
        SetupValidScenario(booking, _owner.Id);

        await CreateUseCase().ExecuteAsync(booking.Id, _owner.Id, BookingStatus.CONFIRMED);

        _bookingRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Booking>(b => b.Status == BookingStatus.CONFIRMED)), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    // --- Erreurs d'accès et de données ---

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        _bookingRepositoryMock.Setup(r => r.FindAsync(1))
            .ReturnsAsync(CreateBookingWithStatus(BookingStatus.PENDING));
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>()))
            .ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(
            () => CreateUseCase().ExecuteAsync(1, 0, BookingStatus.CONFIRMED));
    }

    [Test]
    public void ExecuteAsync_BookingNotFound_ThrowsBookingNotFoundException()
    {
        _bookingRepositoryMock.Setup(r => r.FindAsync(99))
            .ReturnsAsync((Booking?)null);
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id))
            .ReturnsAsync(_owner);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(new List<Message>());
        _conversationRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>()))
            .ReturnsAsync((Conversation?)null);

        Assert.ThrowsAsync<BookingNotFoundException>(
            () => CreateUseCase().ExecuteAsync(99, _owner.Id, BookingStatus.CONFIRMED));
    }

    [Test]
    public void ExecuteAsync_ConversationNotFound_ThrowsConversationNotFoundException()
    {
        _bookingRepositoryMock.Setup(r => r.FindAsync(1))
            .ReturnsAsync(CreateBookingWithStatus(BookingStatus.PENDING));
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id))
            .ReturnsAsync(_owner);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(new List<Message>());

        Assert.ThrowsAsync<ConversationNotFoundException>(
            () => CreateUseCase().ExecuteAsync(1, _owner.Id, BookingStatus.CONFIRMED));
    }

    [Test]
    public void ExecuteAsync_UserNotInConversation_ThrowsUnauthorizedBookingAccessException()
    {
        var outsideUser = new User
        {
            Id = 99,
            Username = "outsider",
            Email = "outsider@example.com",
            FirstName = "Outsider",
            LastName = "User",
            Status = UserStatus.PENDING
        };

        var booking = CreateBookingWithStatus(BookingStatus.PENDING);
        _bookingRepositoryMock.Setup(r => r.FindAsync(booking.Id))
            .ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(outsideUser.Id))
            .ReturnsAsync(outsideUser);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(new List<Message> { _bookingMessage });
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);

        Assert.ThrowsAsync<UnauthorizedBookingAccessException>(
            () => CreateUseCase().ExecuteAsync(booking.Id, outsideUser.Id, BookingStatus.CONFIRMED));
    }

    // --- Tests ProcessTransitionsAsync (CRON) ---

    private Booking CreateBookingWithDates(long id, BookingStatus status, DateTime startDate, DateTime endDate)
    {
        return new Booking
        {
            Id = id,
            Borrower = _borrower,
            BorrowerId = _borrower.Id,
            Listing = _listing,
            ListingId = _listing.Id,
            CreatedAt = DateTime.UtcNow,
            StartDate = startDate,
            EndDate = endDate,
            Status = status
        };
    }

    private void SetupMessagesForBooking(Booking booking)
    {
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.Is<Expression<Func<Message, bool>>>(
                expr => true)))
            .ReturnsAsync(
            [
                new Message
                {
                    Id = 1,
                    ConversationId = _conversation.Id,
                    Conversation = _conversation,
                    SenderId = _borrower.Id,
                    Sender = _borrower,
                    BookingId = booking.Id,
                    Booking = booking,
                    Content = "Demande de réservation",
                    CreatedAt = DateTime.UtcNow
                }
            ]);

        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Message>()))
            .ReturnsAsync((Message m) => m);
        _conversationRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>()))
            .Returns(Task.CompletedTask);
    }

    [Test]
    public async Task ProcessTransitionsAsync_ConfirmedBookingPastStartDate_TransitionsToConfirmedPhotoRequired()
    {
        var booking = CreateBookingWithDates(1, BookingStatus.CONFIRMED, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);
        SetupMessagesForBooking(booking);

        await CreateUseCase().ProcessTransitionsAsync();

        Assert.That(booking.Status, Is.EqualTo(BookingStatus.CONFIRMED_PHOTO_REQUIRED));
    }

    [Test]
    public async Task ProcessTransitionsAsync_ConfirmedBookingOnStartDate_TransitionsToConfirmedPhotoRequired()
    {
        var booking = CreateBookingWithDates(1, BookingStatus.CONFIRMED, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);
        SetupMessagesForBooking(booking);

        await CreateUseCase().ProcessTransitionsAsync();

        Assert.That(booking.Status, Is.EqualTo(BookingStatus.CONFIRMED_PHOTO_REQUIRED));
    }

    [Test]
    public async Task ProcessTransitionsAsync_InProgressBookingPastEndDate_TransitionsToInProgressPhotoRequired()
    {
        var booking = CreateBookingWithDates(2, BookingStatus.IN_PROGRESS, DateTime.UtcNow.Date.AddDays(-10), DateTime.UtcNow.Date);
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);
        SetupMessagesForBooking(booking);

        await CreateUseCase().ProcessTransitionsAsync();

        Assert.That(booking.Status, Is.EqualTo(BookingStatus.IN_PROGRESS_PHOTO_REQUIRED));
    }

    [Test]
    public async Task ProcessTransitionsAsync_InProgressBookingOnEndDate_TransitionsToInProgressPhotoRequired()
    {
        var booking = CreateBookingWithDates(2, BookingStatus.IN_PROGRESS, DateTime.UtcNow.Date.AddDays(-10), DateTime.UtcNow.Date);
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);
        SetupMessagesForBooking(booking);

        await CreateUseCase().ProcessTransitionsAsync();

        Assert.That(booking.Status, Is.EqualTo(BookingStatus.IN_PROGRESS_PHOTO_REQUIRED));
    }

    [Test]
    public async Task ProcessTransitionsAsync_ConfirmedBookingFutureStartDate_RemainsConfirmed()
    {
        var booking = CreateBookingWithDates(3, BookingStatus.CONFIRMED, DateTime.UtcNow.Date.AddDays(5), DateTime.UtcNow.Date.AddDays(10));
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });

        await CreateUseCase().ProcessTransitionsAsync();

        Assert.That(booking.Status, Is.EqualTo(BookingStatus.CONFIRMED));
    }

    [Test]
    public async Task ProcessTransitionsAsync_InProgressBookingFutureEndDate_RemainsInProgress()
    {
        var booking = CreateBookingWithDates(4, BookingStatus.IN_PROGRESS, DateTime.UtcNow.Date.AddDays(-5), DateTime.UtcNow.Date.AddDays(5));
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });

        await CreateUseCase().ProcessTransitionsAsync();

        Assert.That(booking.Status, Is.EqualTo(BookingStatus.IN_PROGRESS));
    }

    [Test]
    public async Task ProcessTransitionsAsync_NoBookingsToTransition_ReturnsZero()
    {
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync([]);

        var result = await CreateUseCase().ProcessTransitionsAsync();

        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public async Task ProcessTransitionsAsync_NoBookingsToTransition_DoesNotCallSaveChanges()
    {
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync([]);

        await CreateUseCase().ProcessTransitionsAsync();

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task ProcessTransitionsAsync_TransitionsOccur_CallsSaveChanges()
    {
        var booking = CreateBookingWithDates(1, BookingStatus.CONFIRMED, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);
        SetupMessagesForBooking(booking);

        await CreateUseCase().ProcessTransitionsAsync();

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ProcessTransitionsAsync_TransitionOccurs_CreatesMessageInConversation()
    {
        var booking = CreateBookingWithDates(1, BookingStatus.CONFIRMED, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);
        SetupMessagesForBooking(booking);

        await CreateUseCase().ProcessTransitionsAsync();

        _messageRepositoryMock.Verify(r => r.CreateAsync(It.Is<Message>(m =>
            m.ConversationId == _conversation.Id &&
            m.BookingId == booking.Id)), Times.Once);
    }

    [Test]
    public async Task ProcessTransitionsAsync_TransitionOccurs_UpdatesConversation()
    {
        var booking = CreateBookingWithDates(1, BookingStatus.CONFIRMED, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return func(booking) ? [booking] : [];
            });
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);
        SetupMessagesForBooking(booking);

        await CreateUseCase().ProcessTransitionsAsync();

        _conversationRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Conversation>(c =>
            c.Id == _conversation.Id)), Times.Once);
    }

    [Test]
    public async Task ProcessTransitionsAsync_MultipleBookings_ReturnsCorrectCount()
    {
        var booking1 = CreateBookingWithDates(1, BookingStatus.CONFIRMED, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));
        var booking2 = CreateBookingWithDates(2, BookingStatus.CONFIRMED, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(3));
        var booking3 = CreateBookingWithDates(3, BookingStatus.IN_PROGRESS, DateTime.UtcNow.Date.AddDays(-10), DateTime.UtcNow.Date);

        var allBookings = new List<Booking> { booking1, booking2, booking3 };
        _bookingRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync((Expression<Func<Booking, bool>> expr) =>
            {
                var func = expr.Compile();
                return allBookings.Where(func).ToList();
            });
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);

        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync((Expression<Func<Message, bool>> expr) =>
            [
                new Message
                {
                    Id = 1,
                    ConversationId = _conversation.Id,
                    Conversation = _conversation,
                    SenderId = _borrower.Id,
                    Sender = _borrower,
                    Content = "Demande de réservation",
                    CreatedAt = DateTime.UtcNow
                }
            ]);
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Message>()))
            .ReturnsAsync((Message m) => m);
        _conversationRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>()))
            .Returns(Task.CompletedTask);

        var result = await CreateUseCase().ProcessTransitionsAsync();

        Assert.That(result, Is.EqualTo(3));
    }
}
