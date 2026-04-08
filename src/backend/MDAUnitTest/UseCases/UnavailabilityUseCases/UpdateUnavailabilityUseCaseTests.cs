using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UnavailabilityExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.UnavailabilityUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UnavailabilityUseCases;

[TestFixture]
public class UpdateUnavailabilityUseCaseTests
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

    private static readonly Unavailability _unavailability = new()
    {
        Id = 1,
        StartDate = new DateTime(2026, 3, 1),
        EndDate = new DateTime(2026, 3, 5),
        Listing = _listing,
        ListingId = 1
    };

    private static readonly DateTime _newStartDate = new(2026, 4, 1);
    private static readonly DateTime _newEndDate = new(2026, 4, 10);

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
        _unavailabilityRepositoryMock.Setup(r => r.FindAsync(_unavailability.Id)).ReturnsAsync(_unavailability);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);
    }

    [Test]
    public async Task ExecuteAsync_ValidUpdate_ReturnsUpdatedUnavailability()
    {
        SetupValidScenario();
        var dto = new UpdateUnavailabilityDto { StartDate = _newStartDate, EndDate = _newEndDate };
        var uc = new UpdateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(_unavailability.Id, _owner.Id, dto);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.StartDate, Is.EqualTo(_newStartDate));
            Assert.That(result.EndDate, Is.EqualTo(_newEndDate));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidUpdate_CallsSaveChanges()
    {
        SetupValidScenario();
        var dto = new UpdateUnavailabilityDto { StartDate = _newStartDate, EndDate = _newEndDate };
        var uc = new UpdateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(_unavailability.Id, _owner.Id, dto);

        _unavailabilityRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Unavailability>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        var dto = new UpdateUnavailabilityDto { StartDate = _newStartDate, EndDate = _newEndDate };
        var uc = new UpdateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(_unavailability.Id, 99, dto));
    }

    [Test]
    public void ExecuteAsync_UnavailabilityNotFound_ThrowsUnavailabilityNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id)).ReturnsAsync(_owner);
        _unavailabilityRepositoryMock.Setup(r => r.FindAsync(999L)).ReturnsAsync((Unavailability?)null);

        var dto = new UpdateUnavailabilityDto { StartDate = _newStartDate, EndDate = _newEndDate };
        var uc = new UpdateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UnavailabilityNotFoundException>(() => uc.ExecuteAsync(999L, _owner.Id, dto));
    }

    [Test]
    public void ExecuteAsync_NotOwner_ThrowsUnauthorizedUnavailabilityAccessException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_otherUser.Id)).ReturnsAsync(_otherUser);
        _unavailabilityRepositoryMock.Setup(r => r.FindAsync(_unavailability.Id)).ReturnsAsync(_unavailability);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);

        var dto = new UpdateUnavailabilityDto { StartDate = _newStartDate, EndDate = _newEndDate };
        var uc = new UpdateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UnauthorizedUnavailabilityAccessException>(() => uc.ExecuteAsync(_unavailability.Id, _otherUser.Id, dto));
    }

    [Test]
    public void ExecuteAsync_StartDateAfterEndDate_ThrowsInvalidUnavailabilityDatesException()
    {
        SetupValidScenario();
        var dto = new UpdateUnavailabilityDto { StartDate = _newEndDate, EndDate = _newStartDate };
        var uc = new UpdateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUnavailabilityDatesException>(() => uc.ExecuteAsync(_unavailability.Id, _owner.Id, dto));
    }

    [Test]
    public void ExecuteAsync_StartDateEqualsEndDate_ThrowsInvalidUnavailabilityDatesException()
    {
        SetupValidScenario();
        var dto = new UpdateUnavailabilityDto { StartDate = _newStartDate, EndDate = _newStartDate };
        var uc = new UpdateUnavailabilityUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUnavailabilityDatesException>(() => uc.ExecuteAsync(_unavailability.Id, _owner.Id, dto));
    }
}
