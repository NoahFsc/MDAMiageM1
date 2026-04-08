using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UnavailabilityExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.UnavailabilityUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UnavailabilityUseCases;

[TestFixture]
public class CreateUnavailabilityUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private Mock<IUnavailabilityRepository> _unavailabilityRepositoryMock;

    private static readonly User _owner = new()
    {
        Id = 1,
        Username = "owner",
        Email = "owner@test.com",
        FirstName = "Owner",
        LastName = "Test",
        Status = UserStatus.PENDING
    };

    private static readonly User _otherUser = new()
    {
        Id = 2,
        Username = "other",
        Email = "other@test.com",
        FirstName = "Other",
        LastName = "User",
        Status = UserStatus.PENDING
    };

    private static readonly Category _category = new()
    {
        Id = 1,
        Label = "Outils"
    };

    private static readonly Listing _listing = new()
    {
        Id = 1,
        Title = "Perceuse",
        Details = "Perceuse sans fil",
        Owner = _owner,
        OwnerId = 1,
        Category = _category,
        CategoryId = 1,
        CreatedAt = DateTime.UtcNow,
        Status = ListingStatus.ACTIVE,
        Type = ListingType.CLASSIC,
        Depots = [DepotType.HOME],
        Timeslots = [TimeslotType.WEEKEND]
    };

    private static readonly DateTime _startDate = new(2026, 3, 1);
    private static readonly DateTime _endDate = new(2026, 3, 5);

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _listingRepositoryMock = new Mock<IListingRepository>();
        _unavailabilityRepositoryMock = new Mock<IUnavailabilityRepository>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UnavailabilityRepository()).Returns(_unavailabilityRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
    }

    private void SetupValidScenario()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id)).ReturnsAsync(_owner);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);
        _unavailabilityRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Unavailability>()))
            .ReturnsAsync((Unavailability u) => new Unavailability
            {
                Id = 1,
                StartDate = u.StartDate,
                EndDate = u.EndDate,
                Listing = u.Listing,
                ListingId = u.ListingId
            });
    }

    [Test]
    public async Task ExecuteAsync_ValidUnavailability_ReturnsCreatedUnavailability()
    {
        SetupValidScenario();
        var dto = new CreateUnavailabilityDto { ListingId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(_owner.Id, dto);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.StartDate, Is.EqualTo(_startDate));
            Assert.That(result.EndDate, Is.EqualTo(_endDate));
            Assert.That(result.ListingId, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidUnavailability_CallsSaveChanges()
    {
        SetupValidScenario();
        var dto = new CreateUnavailabilityDto { ListingId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(_owner.Id, dto);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        var dto = new CreateUnavailabilityDto { ListingId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(99, dto));
    }

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        var dto = new CreateUnavailabilityDto { ListingId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(0, dto));
    }

    [Test]
    public void ExecuteAsync_ListingNotFound_ThrowsListingNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id)).ReturnsAsync(_owner);
        _listingRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((Listing?)null);

        var dto = new CreateUnavailabilityDto { ListingId = 999, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ListingNotFoundException>(() => uc.ExecuteAsync(_owner.Id, dto));
    }

    [Test]
    public void ExecuteAsync_NotOwner_ThrowsUnauthorizedUnavailabilityAccessException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_otherUser.Id)).ReturnsAsync(_otherUser);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);

        var dto = new CreateUnavailabilityDto { ListingId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UnauthorizedUnavailabilityAccessException>(() => uc.ExecuteAsync(_otherUser.Id, dto));
    }

    [Test]
    public void ExecuteAsync_StartDateAfterEndDate_ThrowsInvalidUnavailabilityDatesException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id)).ReturnsAsync(_owner);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);

        var dto = new CreateUnavailabilityDto { ListingId = 1, StartDate = _endDate, EndDate = _startDate };
        var uc = new CreateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUnavailabilityDatesException>(() => uc.ExecuteAsync(_owner.Id, dto));
    }

    [Test]
    public void ExecuteAsync_StartDateEqualsEndDate_ThrowsInvalidUnavailabilityDatesException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id)).ReturnsAsync(_owner);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);

        var dto = new CreateUnavailabilityDto { ListingId = 1, StartDate = _startDate, EndDate = _startDate };
        var uc = new CreateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUnavailabilityDatesException>(() => uc.ExecuteAsync(_owner.Id, dto));
    }
}
