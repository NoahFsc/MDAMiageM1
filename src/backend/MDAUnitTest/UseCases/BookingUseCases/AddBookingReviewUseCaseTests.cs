using System.Linq.Expressions;
using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.BookingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.BookingUseCases;

[TestFixture]
public class AddBookingReviewUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IMessageRepository> _messageRepositoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;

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

    private static readonly Category _category = new() { Id = 1, Label = "Outils" };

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

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();

        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MessageRepository()).Returns(_messageRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
    }

    private static Booking CreateFinishedBooking(int? note = null) => new()
    {
        Id = 1,
        Borrower = _borrower,
        BorrowerId = 1,
        Listing = _listing,
        ListingId = 1,
        CreatedAt = DateTime.UtcNow,
        StartDate = new DateTime(2026, 1, 1),
        EndDate = new DateTime(2026, 1, 5),
        Status = BookingStatus.FINISHED,
        Note = note
    };

    private static Message CreateBookingMessage(long bookingId = 1, long conversationId = 1) => new()
    {
        Id = 1,
        BookingId = bookingId,
        ConversationId = conversationId,
        Conversation = _conversation,
        Sender = _borrower,
        Content = string.Empty,
        CreatedAt = DateTime.UtcNow
    };

    private void SetupValidScenario()
    {
        var booking = CreateFinishedBooking();
        var message = CreateBookingMessage();

        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);
        _messageRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync([message]);
        _conversationRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_conversation);
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);
    }

    private AddBookingReviewUseCase CreateUseCase() => new(_repositoryFactoryMock.Object);

    [Test]
    public async Task ExecuteAsync_ValidReview_ReturnsUpdatedBooking()
    {
        SetupValidScenario();

        var result = await CreateUseCase().ExecuteAsync(1L, 1L, 4, "Très bonne expérience");

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Note, Is.EqualTo(4));
            Assert.That(result.Comment, Is.EqualTo("Très bonne expérience"));
            Assert.That(result.ReviewDate, Is.Not.Null);
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidReview_CallsUpdateAndSave()
    {
        SetupValidScenario();

        await CreateUseCase().ExecuteAsync(1L, 1L, 4, "Très bonne expérience");

        _bookingRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Booking>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_EmptyComment_ThrowsBookingCommentEmptyException()
    {
        var booking = CreateFinishedBooking();
        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);

        Assert.ThrowsAsync<BookingCommentEmptyException>(() =>
            CreateUseCase().ExecuteAsync(1L, 1L, 4, ""));
    }

    [Test]
    public void ExecuteAsync_WhitespaceComment_ThrowsBookingCommentEmptyException()
    {
        var booking = CreateFinishedBooking();
        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);

        Assert.ThrowsAsync<BookingCommentEmptyException>(() =>
            CreateUseCase().ExecuteAsync(1L, 1L, 4, "   "));
    }

    [Test]
    public void ExecuteAsync_NoteTooLow_ThrowsBookingNoteOutOfRangeException()
    {
        var booking = CreateFinishedBooking();
        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);

        Assert.ThrowsAsync<BookingNoteOutOfRangeException>(() =>
            CreateUseCase().ExecuteAsync(1L, 1L, 0, "Bon retour"));
    }

    [Test]
    public void ExecuteAsync_NoteTooHigh_ThrowsBookingNoteOutOfRangeException()
    {
        var booking = CreateFinishedBooking();
        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);

        Assert.ThrowsAsync<BookingNoteOutOfRangeException>(() =>
            CreateUseCase().ExecuteAsync(1L, 1L, 6, "Bon retour"));
    }

    [Test]
    public void ExecuteAsync_UserIsNotBorrower_ThrowsUnauthorizedBookingAccessException()
    {
        var booking = CreateFinishedBooking();
        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(99L)).ReturnsAsync(_owner);

        // userId=99 != booking.BorrowerId=1
        Assert.ThrowsAsync<UnauthorizedBookingAccessException>(() =>
            CreateUseCase().ExecuteAsync(1L, 99L, 4, "Bon retour"));
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        var booking = CreateFinishedBooking();
        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(1L, 1L, 4, "Bon retour"));
    }

    [Test]
    public void ExecuteAsync_BookingNotFound_ThrowsBookingNotFoundException()
    {
        _bookingRepositoryMock.Setup(r => r.FindAsync(99L)).ReturnsAsync((Booking?)null);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);

        Assert.ThrowsAsync<BookingNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(99L, 1L, 4, "Bon retour"));
    }

    [Test]
    public void ExecuteAsync_ConversationNotFound_ThrowsConversationNotFoundException()
    {
        var booking = CreateFinishedBooking();
        var message = CreateBookingMessage();

        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);
        _messageRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync([message]);
        _conversationRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync((Conversation?)null);

        Assert.ThrowsAsync<ConversationNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(1L, 1L, 4, "Bon retour"));
    }

    [Test]
    public void ExecuteAsync_BookingNotFinished_ThrowsBookingNotFinishedException()
    {
        var booking = new Booking
        {
            Id = 1,
            Borrower = _borrower,
            BorrowerId = 1,
            Listing = _listing,
            ListingId = 1,
            CreatedAt = DateTime.UtcNow,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 5),
            Status = BookingStatus.PENDING,
            Note = null
        };
        var message = CreateBookingMessage();

        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);
        _messageRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync([message]);
        _conversationRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_conversation);

        Assert.ThrowsAsync<BookingNotFinishedException>(() =>
            CreateUseCase().ExecuteAsync(1L, 1L, 4, "Bon retour"));
    }

    [Test]
    public void ExecuteAsync_BookingAlreadyReviewed_ThrowsBookingAlreadyReviewedException()
    {
        var booking = CreateFinishedBooking(note: 3);
        var message = CreateBookingMessage();

        _bookingRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(booking);
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_borrower);
        _messageRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync([message]);
        _conversationRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_conversation);

        Assert.ThrowsAsync<BookingAlreadyReviewedException>(() =>
            CreateUseCase().ExecuteAsync(1L, 1L, 4, "Bon retour"));
    }
}
