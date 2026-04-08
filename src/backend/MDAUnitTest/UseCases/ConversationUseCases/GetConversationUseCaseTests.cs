using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.ConversationUseCases;
using Moq;

namespace MDAUnitTest.UseCases.ConversationUseCases;

[TestFixture]
public class GetConversationUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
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
        _conversationRepositoryMock = new Mock<IConversationRepository>();

        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidConversation_ReturnsConversation()
    {
        long conversationId = 1;
        long userId = 1;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);

        var uc = new GetConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(_conversation.Id));
            Assert.That(result.ListingId, Is.EqualTo(_conversation.ListingId));
            Assert.That(result.BorrowerId, Is.EqualTo(_conversation.BorrowerId));
        });
    }

    [Test]
    public void ExecuteAsync_ConversationNotFound_ThrowsConversationNotFoundException()
    {
        long conversationId = 999;
        long userId = 1;

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync((Conversation?)null);

        var uc = new GetConversationUseCase(_repositoryFactoryMock.Object);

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

        var uc = new GetConversationUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UnauthorizedConversationAccessException>(
            async () => await uc.ExecuteAsync(conversationId, userId));
    }

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        long conversationId = 1;
        long userId = 0;

        var uc = new GetConversationUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(
            async () => await uc.ExecuteAsync(conversationId, userId));
    }

    [Test]
    public async Task ExecuteAsync_BorrowerAccess_ReturnsConversation()
    {
        long conversationId = 1;
        long userId = 1; // Borrower

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);

        var uc = new GetConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.BorrowerId, Is.EqualTo(userId));
    }

    [Test]
    public async Task ExecuteAsync_OwnerAccess_ReturnsConversation()
    {
        long conversationId = 1;
        long userId = 2; // Owner

        _conversationRepositoryMock.Setup(r => r.FindAsync(conversationId))
            .ReturnsAsync(_conversation);

        var uc = new GetConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(conversationId, userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Listing.OwnerId, Is.EqualTo(userId));
    }
}
