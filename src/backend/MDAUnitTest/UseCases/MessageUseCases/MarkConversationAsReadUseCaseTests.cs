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
public class MarkConversationAsReadUseCaseTests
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

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();

        _repositoryFactoryMock.Setup(f => f.MessageRepository()).Returns(_messageRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
    }

    [Test]
    public async Task ExecuteAsync_WithUnreadMessages_MarksThemAsRead()
    {
        long conversationId = 1;
        long userId = 1; // Borrower reading owner's messages

        var unreadMessages = new List<Message>
        {
            new Message
            {
                Id = 1,
                Conversation = _conversation,
                ConversationId = conversationId,
                Sender = _owner,
                SenderId = 2, // From owner
                Content = "Message 1",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            },
            new Message
            {
                Id = 2,
                Conversation = _conversation,
                ConversationId = conversationId,
                Sender = _owner,
                SenderId = 2, // From owner
                Content = "Message 2",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            }
        };

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(unreadMessages);
        _messageRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Message>()))
            .Returns(Task.CompletedTask);

        var uc = new MarkConversationAsReadUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.EqualTo(2));
        _messageRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Message>()), Times.Exactly(2));
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_NoUnreadMessages_ReturnsZero()
    {
        long conversationId = 1;
        long userId = 1;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(new List<Message>());

        var uc = new MarkConversationAsReadUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.EqualTo(0));
        _messageRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Message>()), Times.Never);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_OnlyMarksOtherUserMessages()
    {
        long conversationId = 1;
        long userId = 1; // Borrower

        var messages = new List<Message>
        {
            new Message
            {
                Id = 1,
                Conversation = _conversation,
                ConversationId = conversationId,
                Sender = _owner,
                SenderId = 2, // From owner - should be marked
                Content = "Message from owner",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            }
        };

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(messages);
        _messageRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Message>()))
            .Returns(Task.CompletedTask);

        var uc = new MarkConversationAsReadUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.EqualTo(1));
        Assert.That(messages[0].IsRead, Is.True);
    }

    [Test]
    public void ExecuteAsync_ConversationNotFound_ThrowsConversationNotFoundException()
    {
        long conversationId = 999;
        long userId = 1;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync((Conversation?)null);

        var uc = new MarkConversationAsReadUseCase(_repositoryFactoryMock.Object);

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

        var uc = new MarkConversationAsReadUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UnauthorizedConversationAccessException>(
            async () => await uc.ExecuteAsync(conversationId, userId));
    }

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        long conversationId = 1;
        long userId = 0;

        var uc = new MarkConversationAsReadUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(
            async () => await uc.ExecuteAsync(conversationId, userId));
    }

    [Test]
    public async Task ExecuteAsync_OwnerMarkingMessages_WorksCorrectly()
    {
        long conversationId = 1;
        long userId = 2; // Owner reading borrower's messages

        var unreadMessages = new List<Message>
        {
            new Message
            {
                Id = 1,
                Conversation = _conversation,
                ConversationId = conversationId,
                Sender = _borrower,
                SenderId = 1, // From borrower
                Content = "Message from borrower",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            }
        };

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(unreadMessages);
        _messageRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Message>()))
            .Returns(Task.CompletedTask);

        var uc = new MarkConversationAsReadUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.EqualTo(1));
        Assert.That(unreadMessages[0].IsRead, Is.True);
    }
}
