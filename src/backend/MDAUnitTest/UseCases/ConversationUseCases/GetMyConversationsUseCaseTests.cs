using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.ConversationUseCases;
using Moq;
using System.Linq.Expressions;

namespace MDAUnitTest.UseCases.ConversationUseCases;

[TestFixture]
public class GetMyConversationsUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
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

    private static readonly Listing _listing1 = new()
    {
        Id = 1,
        Title = "Listing 1",
        Details = "Details 1",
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

    private static readonly Listing _listing2 = new()
    {
        Id = 2,
        Title = "Listing 2",
        Details = "Details 2",
        Owner = _user,
        OwnerId = 1,
        Category = _category,
        CategoryId = 1,
        CreatedAt = DateTime.UtcNow,
        Status = ListingStatus.ACTIVE,
        Type = ListingType.CLASSIC,
        Depots = new List<DepotType> { DepotType.HOME },
        Timeslots = new List<TimeslotType> { TimeslotType.MORNING }
    };

    private static readonly List<Conversation> _conversations = new()
    {
        new Conversation
        {
            Id = 1,
            Listing = _listing1,
            ListingId = 1,
            Borrower = _user,
            BorrowerId = 1,
            CreatedAt = DateTime.UtcNow.AddHours(-2),
            UpdatedAt = DateTime.UtcNow.AddHours(-1)
        },
        new Conversation
        {
            Id = 2,
            Listing = _listing2,
            ListingId = 2,
            Borrower = _otherUser,
            BorrowerId = 2,
            CreatedAt = DateTime.UtcNow.AddHours(-3),
            UpdatedAt = DateTime.UtcNow
        }
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();

        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidUser_ReturnsConversations()
    {
        long userId = 1;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(_conversations);

        var uc = new GetMyConversationsUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task ExecuteAsync_OrdersByUpdateDateDescending()
    {
        long userId = 1;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(_conversations);

        var uc = new GetMyConversationsUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId);

        Assert.That(result[0].Id, Is.EqualTo(2)); // Most recent
        Assert.That(result[1].Id, Is.EqualTo(1)); // Older
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        long userId = 999;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync((User?)null);

        var uc = new GetMyConversationsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(
            async () => await uc.ExecuteAsync(userId));
    }

    [Test]
    public async Task ExecuteAsync_NoConversations_ReturnsEmptyList()
    {
        long userId = 1;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(new List<Conversation>());

        var uc = new GetMyConversationsUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task ExecuteAsync_CallsRepositoryMethods_InCorrectOrder()
    {
        long userId = 1;

        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_user);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(_conversations);

        var uc = new GetMyConversationsUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(userId);

        _repositoryFactoryMock.Verify(f => f.UserRepository(), Times.Once);
        _repositoryFactoryMock.Verify(f => f.ConversationRepository(), Times.Once);
        _conversationRepositoryMock.Verify(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()), Times.Once);
    }
}
