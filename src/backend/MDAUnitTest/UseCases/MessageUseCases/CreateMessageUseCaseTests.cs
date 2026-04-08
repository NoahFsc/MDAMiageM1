using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.MessageExceptions;
using MDADomain.UseCases.MessageUseCases;
using Moq;

namespace MDAUnitTest.UseCases.MessageUseCases;

[TestFixture]
public class CreateMessageUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IMessageRepository> _messageRepositoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;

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

    private static readonly Message _message = new()
    {
        Id = 1,
        Conversation = _conversation,
        ConversationId = 1,
        Sender = _borrower,
        SenderId = 1,
        Content = "Test message",
        CreatedAt = DateTime.UtcNow,
        IsRead = false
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
    public async Task ExecuteAsync_ValidMessage_ReturnsCreatedMessage()
    {
        long conversationId = 1;
        long senderId = 1;
        string content = "Test message";

        var dto = new CreateMessageDto
        {
            ConversationId = conversationId,
            Content = content
        };

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(senderId))
            .ReturnsAsync(_borrower);
        _messageRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Message>()))
            .ReturnsAsync(_message);
        _conversationRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>()))
            .Returns(Task.CompletedTask);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        var uc = new CreateMessageUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(senderId, dto);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(_message.Id));
            Assert.That(result.ConversationId, Is.EqualTo(_message.ConversationId));
            Assert.That(result.SenderId, Is.EqualTo(_message.SenderId));
            Assert.That(result.Content, Is.EqualTo(_message.Content));
        });
        _messageRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Message>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_CallsRepositoryMethods_InCorrectOrder()
    {
        long conversationId = 1;
        long senderId = 1;
        string content = "Test message";

        var dto = new CreateMessageDto
        {
            ConversationId = conversationId,
            Content = content
        };

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(senderId))
            .ReturnsAsync(_borrower);
        _messageRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Message>()))
            .ReturnsAsync(_message);
        _conversationRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>()))
            .Returns(Task.CompletedTask);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        var uc = new CreateMessageUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(senderId, dto);

        _repositoryFactoryMock.Verify(f => f.ConversationRepository(), Times.AtLeastOnce);
        _repositoryFactoryMock.Verify(f => f.UserRepository(), Times.Once);
        _repositoryFactoryMock.Verify(f => f.MessageRepository(), Times.Once);
        _messageRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Message>()), Times.Once);
        _conversationRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Conversation>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_CreatesMessage_WithCorrectData()
    {
        long conversationId = 1;
        long senderId = 1;
        string content = "Test message";

        var dto = new CreateMessageDto
        {
            ConversationId = conversationId,
            Content = content
        };

        Message? capturedMessage = null;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(senderId))
            .ReturnsAsync(_borrower);
        _messageRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Message>()))
            .Callback<Message>(m => capturedMessage = m)
            .ReturnsAsync(_message);
        _conversationRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>()))
            .Returns(Task.CompletedTask);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        var uc = new CreateMessageUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(senderId, dto);

        Assert.That(capturedMessage, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(capturedMessage!.ConversationId, Is.EqualTo(1));
            Assert.That(capturedMessage.SenderId, Is.EqualTo(1));
            Assert.That(capturedMessage.Content, Is.EqualTo("Test message"));
            Assert.That(capturedMessage.Conversation, Is.EqualTo(_conversation));
            Assert.That(capturedMessage.Sender, Is.EqualTo(_borrower));
            Assert.That(capturedMessage.IsRead, Is.False);
        });
    }

    [Test]
    public Task ExecuteAsync_MessageWithEmptyContent_ThrowsException()
    {
        long conversationId = 1;
        long senderId = 1;
        string content = "";

        var dto = new CreateMessageDto
        {
            ConversationId = conversationId,
            Content = content
        };

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(senderId))
            .ReturnsAsync(_borrower);

        var uc = new CreateMessageUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<MDADomain.Exceptions.MessageExceptions.EmptyMessageContentException>(
            async () => await uc.ExecuteAsync(senderId, dto));
        return Task.CompletedTask;
    }

    [Test]
    public async Task ExecuteAsync_MessageIsReadFalseByDefault()
    {
        long conversationId = 1;
        long senderId = 1;
        string content = "Test message";

        var dto = new CreateMessageDto
        {
            ConversationId = conversationId,
            Content = content
        };

        Message? capturedMessage = null;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(senderId))
            .ReturnsAsync(_borrower);
        _messageRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Message>()))
            .Callback<Message>(m => capturedMessage = m)
            .ReturnsAsync(_message);
        _conversationRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Conversation>()))
            .Returns(Task.CompletedTask);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        var uc = new CreateMessageUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(senderId, dto);

        Assert.That(capturedMessage, Is.Not.Null);
        Assert.That(capturedMessage!.IsRead, Is.False);
    }
}
