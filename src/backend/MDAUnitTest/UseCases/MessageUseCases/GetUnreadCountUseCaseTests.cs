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
public class GetUnreadCountUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IMessageRepository> _messageRepositoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;

    private static readonly User _user = new()
    {
        Id = 1,
        Username = "testuser",
        Email = "test@example.com",
        FirstName = "Test",
        LastName = "User",
        Status = UserStatus.PENDING
    };

    private static readonly User _otherUser = new()
    {
        Id = 2,
        Username = "other",
        Email = "other@example.com",
        FirstName = "Other",
        LastName = "User",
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
        Owner = _otherUser,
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
        Borrower = _user,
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
        _userRepositoryMock = new Mock<IUserRepository>();

        _repositoryFactoryMock.Setup(f => f.MessageRepository()).Returns(_messageRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_SpecificConversation_ReturnsUnreadCount()
    {
        long userId = 1;
        long conversationId = 1;

        var unreadMessages = new List<Message>
        {
            new Message { Id = 1, Conversation = _conversation, ConversationId = 1, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false },
            new Message { Id = 2, Conversation = _conversation, ConversationId = 1, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false }
        };

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(unreadMessages);

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId, conversationId);

        Assert.That(result, Is.EqualTo(2));
    }

    [Test]
    public async Task ExecuteAsync_AllConversations_ReturnsUnreadCount()
    {
        long userId = 1;

        var conversations = new List<Conversation> { _conversation };
        var unreadMessages = new List<Message>
        {
            new Message { Id = 1, Conversation = _conversation, ConversationId = 1, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false },
            new Message { Id = 2, Conversation = _conversation, ConversationId = 1, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false },
            new Message { Id = 3, Conversation = _conversation, ConversationId = 1, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false }
        };

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(conversations);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(unreadMessages);

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId);

        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public async Task ExecuteAsync_NoUnreadMessages_ReturnsZero()
    {
        long userId = 1;
        long conversationId = 1;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(new List<Message>());

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId, conversationId);

        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        long userId = 999;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync((User?)null);

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(
            async () => await uc.ExecuteAsync(userId));
    }

    [Test]
    public void ExecuteAsync_ConversationNotFound_ThrowsConversationNotFoundException()
    {
        long userId = 1;
        long conversationId = 999;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync((Conversation?)null);

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ConversationNotFoundException>(
            async () => await uc.ExecuteAsync(userId, conversationId));
    }

    [Test]
    public void ExecuteAsync_UserNotInConversation_ThrowsUnauthorizedConversationAccessException()
    {
        long userId = 999;
        long conversationId = 1;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_otherUser);
        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UnauthorizedConversationAccessException>(
            async () => await uc.ExecuteAsync(userId, conversationId));
    }

    [Test]
    public async Task ExecuteAsync_OnlyCountsMessagesFromOtherUser()
    {
        long userId = 1;
        long conversationId = 1;

        var messages = new List<Message>
        {
            new Message { Id = 1, Conversation = _conversation, ConversationId = 1, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false }, // From other user
            new Message { Id = 2, Conversation = _conversation, ConversationId = 1, Sender = _user, SenderId = 1, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false }, // From current user - should not count
        };

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(messages.Where(m => m.SenderId != userId).ToList());

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId, conversationId);

        Assert.That(result, Is.EqualTo(1));
    }

    [Test]
    public async Task ExecuteAsync_MultipleConversations_CountsAllUnread()
    {
        long userId = 1;

        var conversation2 = new Conversation
        {
            Id = 2,
            Listing = _listing,
            ListingId = 1,
            Borrower = _user,
            BorrowerId = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var conversations = new List<Conversation> { _conversation, conversation2 };
        var unreadMessages = new List<Message>
        {
            new Message { Id = 1, Conversation = _conversation, ConversationId = 1, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false },
            new Message { Id = 2, Conversation = _conversation, ConversationId = 1, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false },
            new Message { Id = 3, Conversation = conversation2, ConversationId = 2, Sender = _otherUser, SenderId = 2, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false }
        };

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(conversations);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(unreadMessages);

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId);

        Assert.That(result, Is.EqualTo(3));
    }

    [Test]
    public async Task ExecuteAsync_UserAsOwner_CountsCorrectly()
    {
        long userId = 2; // Owner
        long conversationId = 1;

        var unreadMessages = new List<Message>
        {
            new Message { Id = 1, Conversation = _conversation, ConversationId = 1, Sender = _user, SenderId = 1, Content = "Test", CreatedAt = DateTime.UtcNow, IsRead = false } // From borrower
        };

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_otherUser);
        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _messageRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>()))
            .ReturnsAsync(unreadMessages);

        var uc = new GetUnreadCountUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId, conversationId);

        Assert.That(result, Is.EqualTo(1));
    }
}
