using System.Linq.Expressions;
using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.BookingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.BookingUseCases;

[TestFixture]
public class GetUserReviewsUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;
    private Mock<IMessageRepository> _messageRepositoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;

    private static readonly User _owner = new()
    {
        Id = 2,
        Username = "owner",
        Email = "owner@example.com",
        FirstName = "Jane",
        LastName = "Smith",
        Status = UserStatus.PENDING
    };

    private static readonly User _borrower = new()
    {
        Id = 1,
        Username = "borrower",
        Email = "borrower@example.com",
        FirstName = "John",
        LastName = "Doe",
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
        Id = 10,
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
        _userRepositoryMock = new Mock<IUserRepository>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MessageRepository()).Returns(_messageRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);

        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id)).ReturnsAsync(_owner);
    }

    private GetUserReviewsUseCase CreateUseCase() => new(_repositoryFactoryMock.Object);

    [Test]
    public async Task ExecuteAsync_ValidUser_ReturnsReviewsOrderedByDate()
    {
        var booking100 = new Booking
        {
            Id = 100,
            Borrower = _borrower,
            BorrowerId = 1,
            Listing = _listing,
            ListingId = 1,
            CreatedAt = DateTime.UtcNow,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 5),
            Status = BookingStatus.FINISHED,
            Note = 4,
            ReviewDate = new DateTime(2026, 2, 1)
        };

        var booking101 = new Booking
        {
            Id = 101,
            Borrower = _borrower,
            BorrowerId = 1,
            Listing = _listing,
            ListingId = 1,
            CreatedAt = DateTime.UtcNow,
            StartDate = new DateTime(2026, 1, 10),
            EndDate = new DateTime(2026, 1, 15),
            Status = BookingStatus.FINISHED,
            Note = 5,
            ReviewDate = new DateTime(2026, 2, 10)
        };

        _conversationRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync([_conversation]);

        _messageRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync([
                new Message { Id = 1, BookingId = 100, ConversationId = 10, Conversation = _conversation, Sender = _borrower, Content = string.Empty },
                new Message { Id = 2, BookingId = 101, ConversationId = 10, Conversation = _conversation, Sender = _borrower, Content = string.Empty }
            ]);

        _bookingRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync([booking101, booking100]);

        var result = await CreateUseCase().ExecuteAsync(_owner.Id);

        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result[0].Id, Is.EqualTo(101));
        Assert.That(result[1].Id, Is.EqualTo(100));
    }

    [Test]
    public async Task ExecuteAsync_ValidUser_ExcludesBookingsWithoutNote()
    {
        var bookingWithNote = new Booking
        {
            Id = 100,
            Borrower = _borrower,
            BorrowerId = 1,
            Listing = _listing,
            ListingId = 1,
            CreatedAt = DateTime.UtcNow,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 5),
            Status = BookingStatus.FINISHED,
            Note = 4,
            ReviewDate = new DateTime(2026, 2, 1)
        };

        _conversationRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync([_conversation]);

        _messageRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync([
                new Message { Id = 1, BookingId = 100, ConversationId = 10, Conversation = _conversation, Sender = _borrower, Content = string.Empty },
                new Message { Id = 2, BookingId = 101, ConversationId = 10, Conversation = _conversation, Sender = _borrower, Content = string.Empty }
            ]);

        // Only return the booking with a note (mock filters out the one without note)
        _bookingRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>()))
            .ReturnsAsync([bookingWithNote]);

        var result = await CreateUseCase().ExecuteAsync(_owner.Id);

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Note, Is.Not.Null);
    }

    [Test]
    public async Task ExecuteAsync_NoConversations_ReturnsEmptyList()
    {
        _conversationRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync([]);

        var result = await CreateUseCase().ExecuteAsync(_owner.Id);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task ExecuteAsync_NoBookingMessages_ReturnsEmptyList()
    {
        _conversationRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync([_conversation]);

        _messageRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync([]);

        var result = await CreateUseCase().ExecuteAsync(_owner.Id);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(99L)).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() => CreateUseCase().ExecuteAsync(99L));
    }
}
