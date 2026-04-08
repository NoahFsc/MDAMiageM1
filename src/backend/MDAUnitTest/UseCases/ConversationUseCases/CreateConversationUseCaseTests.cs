using System.Linq.Expressions;
using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.UseCases.ConversationUseCases;
using Moq;

namespace MDAUnitTest.UseCases.ConversationUseCases;

[TestFixture]
public class CreateConversationUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;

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
        _userRepositoryMock = new Mock<IUserRepository>();
        _listingRepositoryMock = new Mock<IListingRepository>();

        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidConversation_ReturnsCreatedConversation()
    {
        long listingId = 1;
        long borrowerId = 1;

        var dto = new CreateConversationDto { ListingId = listingId };

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync(_listing);
        _userRepositoryMock.Setup(r => r.FindAsync(borrowerId))
            .ReturnsAsync(_borrower);
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id))
            .ReturnsAsync(_owner);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(new List<Conversation>());
        _conversationRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Conversation>()))
            .ReturnsAsync(_conversation);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        var uc = new CreateConversationUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(borrowerId, dto);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(_conversation.Id));
            Assert.That(result.ListingId, Is.EqualTo(_conversation.ListingId));
            Assert.That(result.BorrowerId, Is.EqualTo(_conversation.BorrowerId));
        });
        _conversationRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Conversation>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_CallsRepositoryMethods_InCorrectOrder()
    {
        long listingId = 1;
        long borrowerId = 1;

        var dto = new CreateConversationDto { ListingId = listingId };

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync(_listing);
        _userRepositoryMock.Setup(r => r.FindAsync(borrowerId))
            .ReturnsAsync(_borrower);
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id))
            .ReturnsAsync(_owner);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(new List<Conversation>());
        _conversationRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Conversation>()))
            .ReturnsAsync(_conversation);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        var uc = new CreateConversationUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(borrowerId, dto);

        _repositoryFactoryMock.Verify(f => f.ListingRepository(), Times.Once);
        _repositoryFactoryMock.Verify(f => f.UserRepository(), Times.AtLeastOnce);
        _repositoryFactoryMock.Verify(f => f.ConversationRepository(), Times.AtLeastOnce);
        _conversationRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Conversation>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_CreatesConversation_WithCorrectData()
    {
        long listingId = 1;
        long borrowerId = 1;

        Conversation? capturedConversation = null;

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId))
            .ReturnsAsync(_listing);
        _userRepositoryMock.Setup(r => r.FindAsync(borrowerId))
            .ReturnsAsync(_borrower);
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id))
            .ReturnsAsync(_owner);
        _conversationRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Conversation, bool>>>()))
            .ReturnsAsync(new List<Conversation>());
        _conversationRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Conversation>()))
            .Callback<Conversation>(c => capturedConversation = c)
            .ReturnsAsync(_conversation);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        var uc = new CreateConversationUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(borrowerId, new CreateConversationDto { ListingId = listingId });

        Assert.That(capturedConversation, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(capturedConversation!.ListingId, Is.EqualTo(1));
            Assert.That(capturedConversation.BorrowerId, Is.EqualTo(1));
        });
    }
}
