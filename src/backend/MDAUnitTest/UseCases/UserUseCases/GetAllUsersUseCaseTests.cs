using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.UserUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UserUseCases;

[TestFixture]
public class GetAllUsersUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;

    private static readonly User _user1 = new()
    {
        Id = 1,
        Username = "alice",
        Email = "alice@example.com",
        FirstName = "Alice",
        LastName = "Dupont",
        Phone = "0601020304",
        Street = "14 rue Test",
        City = "Amiens",
        PostalCode = "80000",
        Status = UserStatus.ACTIVE
    };

    private static readonly User _user2 = new()
    {
        Id = 2,
        Username = "bob",
        Email = "bob@example.com",
        FirstName = "Bob",
        LastName = "Martin",
        Phone = "0605060708",
        Street = "10 rue Exemple",
        City = "Paris",
        PostalCode = "75000",
        Status = UserStatus.PENDING
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);

        _bookingRepositoryMock
            .Setup(r => r.GetAverageRatingForUserAsync(It.IsAny<long>()))
            .ReturnsAsync((double?)null);
    }

    [Test]
    public async Task ExecuteAsync_ValidFilter_ReturnsPaginatedResults()
    {
        var filter = new UserFilterDto { Page = 1, PageSize = 12 };
        _userRepositoryMock.Setup(r => r.SearchUsersAsync(filter))
            .ReturnsAsync((new List<User> { _user1, _user2 }, 2));

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync(filter);

        Assert.Multiple(() =>
        {
            Assert.That(result.Items, Has.Count.EqualTo(2));
            Assert.That(result.TotalCount, Is.EqualTo(2));
            Assert.That(result.Page, Is.EqualTo(1));
            Assert.That(result.PageSize, Is.EqualTo(12));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidFilter_ReturnsCorrectUserData()
    {
        var filter = new UserFilterDto { Page = 1, PageSize = 12 };
        _userRepositoryMock.Setup(r => r.SearchUsersAsync(filter))
            .ReturnsAsync((new List<User> { _user1 }, 1));
        _bookingRepositoryMock
            .Setup(r => r.GetAverageRatingForUserAsync(_user1.Id))
            .ReturnsAsync(4.5);

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync(filter);

        var item = result.Items[0];
        Assert.Multiple(() =>
        {
            Assert.That(item.Id, Is.EqualTo(_user1.Id));
            Assert.That(item.Username, Is.EqualTo("alice"));
            Assert.That(item.Email, Is.EqualTo("alice@example.com"));
            Assert.That(item.FirstName, Is.EqualTo("Alice"));
            Assert.That(item.LastName, Is.EqualTo("Dupont"));
            Assert.That(item.Status, Is.EqualTo(UserStatus.ACTIVE));
            Assert.That(item.AverageRating, Is.EqualTo(4.5));
        });
    }

    [Test]
    public async Task ExecuteAsync_WithQuery_PassesFilterToRepository()
    {
        var filter = new UserFilterDto { Query = "alice", Page = 1, PageSize = 12 };
        _userRepositoryMock.Setup(r => r.SearchUsersAsync(filter))
            .ReturnsAsync((new List<User> { _user1 }, 1));

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);
        await uc.ExecuteAsync(filter);

        _userRepositoryMock.Verify(r => r.SearchUsersAsync(filter), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_NoResults_ReturnsEmptyList()
    {
        var filter = new UserFilterDto { Query = "inconnu", Page = 1, PageSize = 12 };
        _userRepositoryMock.Setup(r => r.SearchUsersAsync(filter))
            .ReturnsAsync((new List<User>(), 0));

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync(filter);

        Assert.Multiple(() =>
        {
            Assert.That(result.Items, Is.Empty);
            Assert.That(result.TotalCount, Is.EqualTo(0));
        });
    }

    [Test]
    public void ExecuteAsync_NullFilter_ThrowsInvalidUserFilterException()
    {
        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(null!));
    }

    [Test]
    public void ExecuteAsync_EmptyQuery_ThrowsInvalidUserFilterException()
    {
        var filter = new UserFilterDto { Query = " ", Page = 1, PageSize = 12 };

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public void ExecuteAsync_QueryTooLong_ThrowsInvalidUserFilterException()
    {
        var filter = new UserFilterDto { Query = new string('a', 101), Page = 1, PageSize = 12 };

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public void ExecuteAsync_InvalidPage_ThrowsInvalidUserFilterException()
    {
        var filter = new UserFilterDto { Page = 0, PageSize = 12 };

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public void ExecuteAsync_PageSizeTooLarge_ThrowsInvalidUserFilterException()
    {
        var filter = new UserFilterDto { Page = 1, PageSize = 101 };

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public void ExecuteAsync_PageSizeZero_ThrowsInvalidUserFilterException()
    {
        var filter = new UserFilterDto { Page = 1, PageSize = 0 };

        var uc = new GetAllUsersUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }
}
