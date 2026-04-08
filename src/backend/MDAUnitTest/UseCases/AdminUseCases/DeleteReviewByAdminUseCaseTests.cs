using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.AdminUseCases;
using Moq;

namespace MDAUnitTest.UseCases.AdminUseCases;

[TestFixture]
public class DeleteReviewByAdminUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;

    [SetUp]
    public void SetUp()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
    }

    [Test]
    public async Task ExecuteAsync_ValidAdminAndReviewedBooking_DeletesReview()
    {
        var admin = new User
        {
            Id = 1,
            Username = "admin",
            Email = "admin@mda.fr",
            FirstName = "Admin",
            LastName = "Mairie",
            Status = UserStatus.ACTIVE
        };

        var booking = CreateReviewedBooking();

        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(admin);
        _bookingRepositoryMock.Setup(r => r.FindAsync(booking.Id)).ReturnsAsync(booking);
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);

        var useCase = new DeleteReviewByAdminUseCase(_repositoryFactoryMock.Object);
        var result = await useCase.ExecuteAsync(1L, booking.Id, "inappropriate");

        Assert.Multiple(() =>
        {
            Assert.That(result.Note, Is.Null);
            Assert.That(result.Comment, Is.Null);
            Assert.That(result.ReviewDate, Is.Null);
        });

        _bookingRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Booking>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_AdminNotFound_ThrowsUserNotFoundException()
    {
        var booking = CreateReviewedBooking();

        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync((User?)null);
        _bookingRepositoryMock.Setup(r => r.FindAsync(booking.Id)).ReturnsAsync(booking);

        var useCase = new DeleteReviewByAdminUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => useCase.ExecuteAsync(1L, booking.Id, "inappropriate"));
    }

    [Test]
    public void ExecuteAsync_BookingNotFound_ThrowsBookingNotFoundException()
    {
        var admin = new User
        {
            Id = 1,
            Username = "admin",
            Email = "admin@mda.fr",
            FirstName = "Admin",
            LastName = "Mairie",
            Status = UserStatus.ACTIVE
        };

        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(admin);
        _bookingRepositoryMock.Setup(r => r.FindAsync(99L)).ReturnsAsync((Booking?)null);

        var useCase = new DeleteReviewByAdminUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<BookingNotFoundException>(() => useCase.ExecuteAsync(1L, 99L, "inappropriate"));
    }

    [Test]
    public void ExecuteAsync_BookingWithoutReview_ThrowsBookingNotReviewedException()
    {
        var admin = new User
        {
            Id = 1,
            Username = "admin",
            Email = "admin@mda.fr",
            FirstName = "Admin",
            LastName = "Mairie",
            Status = UserStatus.ACTIVE
        };

        var booking = CreateBookingWithoutReview();

        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(admin);
        _bookingRepositoryMock.Setup(r => r.FindAsync(booking.Id)).ReturnsAsync(booking);

        var useCase = new DeleteReviewByAdminUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<BookingNotReviewedException>(() => useCase.ExecuteAsync(1L, booking.Id, "inappropriate"));
    }

    [Test]
    public async Task ExecuteAsync_ValidAdminAndReason_StoresReasonInBooking()
    {
        var admin = new User
        {
            Id = 1,
            Username = "admin",
            Email = "admin@mda.fr",
            FirstName = "Admin",
            LastName = "Mairie",
            Status = UserStatus.ACTIVE
        };

        var booking = CreateReviewedBooking();

        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(admin);
        _bookingRepositoryMock.Setup(r => r.FindAsync(booking.Id)).ReturnsAsync(booking);
        _bookingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);

        var useCase = new DeleteReviewByAdminUseCase(_repositoryFactoryMock.Object);
        var result = await useCase.ExecuteAsync(1L, booking.Id, "spam");

        Assert.That(result.ReviewDeletionReason, Is.EqualTo("spam"));
    }

    private static Booking CreateReviewedBooking() => new()
    {
        Id = 1,
        Borrower = new User
        {
            Id = 2,
            Username = "borrower",
            Email = "borrower@mda.fr",
            FirstName = "Borrower",
            LastName = "User",
            Status = UserStatus.ACTIVE
        },
        BorrowerId = 2,
        Listing = CreateListing(),
        ListingId = 1,
        CreatedAt = DateTime.UtcNow.AddDays(-10),
        StartDate = DateTime.UtcNow.AddDays(-8),
        EndDate = DateTime.UtcNow.AddDays(-6),
        Status = BookingStatus.FINISHED,
        Note = 4,
        Comment = "Très bon prêt",
        ReviewDate = DateTime.UtcNow.AddDays(-5)
    };

    private static Booking CreateBookingWithoutReview() => new()
    {
        Id = 2,
        Borrower = new User
        {
            Id = 2,
            Username = "borrower",
            Email = "borrower@mda.fr",
            FirstName = "Borrower",
            LastName = "User",
            Status = UserStatus.ACTIVE
        },
        BorrowerId = 2,
        Listing = CreateListing(),
        ListingId = 1,
        CreatedAt = DateTime.UtcNow.AddDays(-10),
        StartDate = DateTime.UtcNow.AddDays(-8),
        EndDate = DateTime.UtcNow.AddDays(-6),
        Status = BookingStatus.FINISHED,
        Note = null,
        Comment = null,
        ReviewDate = null
    };

    private static Listing CreateListing() => new()
    {
        Id = 1,
        Title = "Perceuse",
        Details = "Perceuse sans fil",
        Owner = new User
        {
            Id = 3,
            Username = "owner",
            Email = "owner@mda.fr",
            FirstName = "Owner",
            LastName = "User",
            Status = UserStatus.ACTIVE
        },
        OwnerId = 3,
        Category = new Category { Id = 1, Label = "Outils" },
        CategoryId = 1,
        CreatedAt = DateTime.UtcNow.AddDays(-20),
        Status = ListingStatus.ACTIVE,
        Type = ListingType.CLASSIC,
        Depots = [DepotType.HOME],
        Timeslots = [TimeslotType.WEEKEND]
    };
}
