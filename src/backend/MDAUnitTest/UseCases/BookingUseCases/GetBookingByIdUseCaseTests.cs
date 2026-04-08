using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.BookingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.BookingUseCases;

[TestFixture]
public class GetBookingByIdUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;

    private static readonly User _owner = new()
    {
        Id = 1,
        Username = "owner",
        Email = "owner@example.com",
        FirstName = "Jane",
        LastName = "Smith",
        Status = UserStatus.PENDING
    };

    private static readonly User _borrower = new()
    {
        Id = 2,
        Username = "borrower",
        Email = "borrower@example.com",
        FirstName = "John",
        LastName = "Doe",
        Status = UserStatus.PENDING
    };

    private static readonly User _stranger = new()
    {
        Id = 3,
        Username = "stranger",
        Email = "stranger@example.com",
        FirstName = "Bob",
        LastName = "Nobody",
        Status = UserStatus.PENDING
    };

    private static readonly Category _category = new() { Id = 1, Label = "Outils" };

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

    private static readonly Booking _booking = new()
    {
        Id = 1,
        Borrower = _borrower,
        BorrowerId = 2,
        Listing = _listing,
        ListingId = 1,
        CreatedAt = DateTime.UtcNow,
        StartDate = new DateTime(2026, 3, 1),
        EndDate = new DateTime(2026, 3, 5),
        Status = BookingStatus.PENDING
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _listingRepositoryMock = new Mock<IListingRepository>();

        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
    }

    private GetBookingByIdUseCase CreateUseCase() =>
        new(_repositoryFactoryMock.Object);

    [Test]
    public async Task ExecuteAsync_AsBorrower_ReturnsBooking()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_borrower.Id)).ReturnsAsync(_borrower);
        _bookingRepositoryMock.Setup(r => r.FindAsync(_booking.Id)).ReturnsAsync(_booking);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);

        var result = await CreateUseCase().ExecuteAsync(_booking.Id, _borrower.Id);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(_booking.Id));
            Assert.That(result.BorrowerId, Is.EqualTo(_borrower.Id));
            Assert.That(result.ListingId, Is.EqualTo(_listing.Id));
            Assert.That(result.Status, Is.EqualTo(BookingStatus.PENDING));
        });
    }

    [Test]
    public async Task ExecuteAsync_AsOwner_ReturnsBooking()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id)).ReturnsAsync(_owner);
        _bookingRepositoryMock.Setup(r => r.FindAsync(_booking.Id)).ReturnsAsync(_booking);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);

        var result = await CreateUseCase().ExecuteAsync(_booking.Id, _owner.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(_booking.Id));
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(99)).ReturnsAsync((User?)null);
        _bookingRepositoryMock.Setup(r => r.FindAsync(_booking.Id)).ReturnsAsync(_booking);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(_booking.Id, 99));
    }

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(_booking.Id, 0));
    }

    [Test]
    public void ExecuteAsync_BookingNotFound_ThrowsBookingNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_borrower.Id)).ReturnsAsync(_borrower);
        _bookingRepositoryMock.Setup(r => r.FindAsync(99)).ReturnsAsync((Booking?)null);

        Assert.ThrowsAsync<BookingNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(99, _borrower.Id));
    }

    [Test]
    public void ExecuteAsync_UnauthorizedUser_ThrowsUnauthorizedBookingAccessException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_stranger.Id)).ReturnsAsync(_stranger);
        _bookingRepositoryMock.Setup(r => r.FindAsync(_booking.Id)).ReturnsAsync(_booking);
        _listingRepositoryMock.Setup(r => r.FindAsync(_listing.Id)).ReturnsAsync(_listing);

        Assert.ThrowsAsync<UnauthorizedBookingAccessException>(() =>
            CreateUseCase().ExecuteAsync(_booking.Id, _stranger.Id));
    }
}
