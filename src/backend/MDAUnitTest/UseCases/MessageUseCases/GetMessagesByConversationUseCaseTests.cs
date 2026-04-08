using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.MessageUseCases;
using Moq;
using System.Linq.Expressions;

namespace MDAUnitTest.UseCases.MessageUseCases;

[TestFixture]
public class GetMessagesByConversationUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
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

    private static readonly Category _category = new()
    {
        Id = 1,
        Label = "Electronics"
    };

    private static readonly Listing _listing = new()
    {
        Id = 1,
        Title = "Test Listing",
        Details = "Test Details",
        Owner = _owner,
        OwnerId = 2,
        Category = _category,
        CategoryId = 1,
        CreatedAt = DateTime.UtcNow,
        Status = ListingStatus.ACTIVE,
        Type = ListingType.CLASSIC,
        Depots = new List<DepotType> { DepotType.HOME },
        Timeslots = new List<TimeslotType> { TimeslotType.MORNING }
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

    private static readonly List<Message> _messages = new()
    {
        new Message
        {
            Id = 1,
            Conversation = _conversation,
            ConversationId = 1,
            Sender = _borrower,
            SenderId = 1,
            Content = "First message",
            CreatedAt = DateTime.UtcNow.AddMinutes(-2),
            IsRead = true
        },
        new Message
        {
            Id = 2,
            Conversation = _conversation,
            ConversationId = 1,
            Sender = _owner,
            SenderId = 2,
            Content = "Second message",
            CreatedAt = DateTime.UtcNow.AddMinutes(-1),
            IsRead = false
        },
        new Message
        {
            Id = 3,
            Conversation = _conversation,
            ConversationId = 1,
            Sender = _borrower,
            SenderId = 1,
            Content = "Third message",
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        }
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();

        _repositoryFactoryMock.Setup(f => f.MessageRepository()).Returns(_messageRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidConversation_ReturnsMessages()
    {
        long conversationId = 1;
        long userId = 1;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(_messages);

        var uc = new GetMessagesByConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(3));
    }

    [Test]
    public async Task ExecuteAsync_OrdersByCreatedDateAscending()
    {
        long conversationId = 1;
        long userId = 1;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(_messages);

        var uc = new GetMessagesByConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result[0].Id, Is.EqualTo(1)); // Oldest
        Assert.That(result[1].Id, Is.EqualTo(2));
        Assert.That(result[2].Id, Is.EqualTo(3)); // Newest
    }

    [Test]
    public void ExecuteAsync_ConversationNotFound_ThrowsConversationNotFoundException()
    {
        long conversationId = 999;
        long userId = 1;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync((Conversation?)null);

        var uc = new GetMessagesByConversationUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ConversationNotFoundException>(
            async () => await uc.ExecuteAsync(conversationId, userId));
    }

    [Test]
    public void ExecuteAsync_UserNotInConversation_ThrowsUnauthorizedConversationAccessException()
    {
        long conversationId = 1;
        long userId = 999;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);

        var uc = new GetMessagesByConversationUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UnauthorizedConversationAccessException>(
            async () => await uc.ExecuteAsync(conversationId, userId));
    }

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        long conversationId = 1;
        long userId = 0;

        var uc = new GetMessagesByConversationUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(
            async () => await uc.ExecuteAsync(conversationId, userId));
    }

    [Test]
    public async Task ExecuteAsync_NoMessages_ReturnsEmptyList()
    {
        long conversationId = 1;
        long userId = 1;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(new List<Message>());

        var uc = new GetMessagesByConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task ExecuteAsync_BorrowerAccess_ReturnsMessages()
    {
        long conversationId = 1;
        long userId = 1; // Borrower

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(_messages);

        var uc = new GetMessagesByConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(3));
    }

    [Test]
    public async Task ExecuteAsync_OwnerAccess_ReturnsMessages()
    {
        long conversationId = 1;
        long userId = 2; // Owner

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(_messages);

        var uc = new GetMessagesByConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(3));
    }
}
