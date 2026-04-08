using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.ConversationUseCases;
using Moq;
using System.Linq.Expressions;

namespace MDAUnitTest.UseCases.ConversationUseCases;

[TestFixture]
public class GetConversationsByListingUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;

    private static readonly User _owner = new()
    {
        Id = 1,
        Username = "owner",
        Email = "owner@example.com",
        FirstName = "Owner",
        LastName = "User",
        Status = UserStatus.PENDING
    };

    private static readonly User _borrower1 = new()
    {
        Id = 2,
        Username = "borrower1",
        Email = "borrower1@example.com",
        FirstName = "Borrower",
        LastName = "One",
        Status = UserStatus.PENDING
    };

    private static readonly User _borrower2 = new()
    {
        Id = 3,
        Username = "borrower2",
        Email = "borrower2@example.com",
        FirstName = "Borrower",
        LastName = "Two",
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
            Listing = _listing,
            ListingId = 1,
            Borrower = _borrower1,
            BorrowerId = 2,
            CreatedAt = DateTime.UtcNow.AddHours(-2),
            UpdatedAt = DateTime.UtcNow.AddHours(-1)
        },
        new Conversation
        {
            Id = 2,
            Listing = _listing,
            ListingId = 1,
            Borrower = _borrower2,
            BorrowerId = 3,
            CreatedAt = DateTime.UtcNow.AddHours(-3),
            UpdatedAt = DateTime.UtcNow
        }
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();
        _listingRepositoryMock = new Mock<IListingRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();

        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidListingAndOwner_ReturnsConversations()
    {
        long listingId = 1;
        long userId = 1; // Owner

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync(_listing);
        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_owner);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(_conversations);

        var uc = new GetConversationsByListingUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(listingId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task ExecuteAsync_OrdersByUpdateDateDescending()
    {
        long listingId = 1;
        long userId = 1;

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync(_listing);
        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_owner);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(_conversations);

        var uc = new GetConversationsByListingUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(listingId, userId);

        Assert.That(result[0].Id, Is.EqualTo(2)); // Most recent
        Assert.That(result[1].Id, Is.EqualTo(1)); // Older
    }

    [Test]
    public void ExecuteAsync_ListingNotFound_ThrowsListingNotFoundException()
    {
        long listingId = 999;
        long userId = 1;

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync((Listing?)null);

        var uc = new GetConversationsByListingUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ListingNotFoundException>(
            async () => await uc.ExecuteAsync(listingId, userId));
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        long listingId = 1;
        long userId = 999;

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync(_listing);
        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync((User?)null);

        var uc = new GetConversationsByListingUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(
            async () => await uc.ExecuteAsync(listingId, userId));
    }

    [Test]
    public async Task ExecuteAsync_BorrowerAccess_ReturnsOnlyTheirConversation()
    {
        long listingId = 1;
        long userId = 2; // Borrower1

        var borrower1Conversation = new List<Conversation> { _conversations[0] };

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync(_listing);
        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_borrower1);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(borrower1Conversation);

        var uc = new GetConversationsByListingUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(listingId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].BorrowerId, Is.EqualTo(userId));
    }

    [Test]
    public async Task ExecuteAsync_NoConversations_ReturnsEmptyList()
    {
        long listingId = 1;
        long userId = 1;

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync(_listing);
        _userRepositoryMock.Setup(r => r.FindAsync(userId))
            .ReturnsAsync(_owner);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(new List<Conversation>());

        var uc = new GetConversationsByListingUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(listingId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));
    }
}
