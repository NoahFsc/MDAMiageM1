using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.AdminUseCases;
using Moq;

namespace MDAUnitTest.UseCases.AdminUseCases;

[TestFixture]
public class GetAllReviewsUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;

    private static readonly User _owner = new()
    {
        Id = 3,
        Username = "owner",
        Email = "owner@mda.fr",
        FirstName = "Owner",
        LastName = "User",
        Status = UserStatus.ACTIVE
    };

    private static readonly User _borrower = new()
    {
        Id = 2,
        Username = "borrower",
        Email = "borrower@mda.fr",
        FirstName = "Borrower",
        LastName = "User",
        Status = UserStatus.ACTIVE
    };

    [SetUp]
    public void SetUp()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();

        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidFilter_ReturnsPaginatedResults()
    {
        var filter = new ReviewFilterDto { Page = 1, PageSize = 12 };
        var bookings = new List<Booking> { CreateReviewedBooking(1), CreateReviewedBooking(2) };

        _bookingRepositoryMock.Setup(r => r.SearchReviewsAsync(filter)).ReturnsAsync((bookings, 2));

        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);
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
    public async Task ExecuteAsync_ValidFilter_MapsBookingToAdminReviewDto()
    {
        var filter = new ReviewFilterDto { Page = 1, PageSize = 12 };
        var booking = CreateReviewedBooking(1);

        _bookingRepositoryMock.Setup(r => r.SearchReviewsAsync(filter)).ReturnsAsync((new List<Booking> { booking }, 1));

        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync(filter);

        var item = result.Items[0];
        Assert.Multiple(() =>
        {
            Assert.That(item.BookingId, Is.EqualTo(1));
            Assert.That(item.Note, Is.EqualTo(4));
            Assert.That(item.Comment, Is.EqualTo("Très bon prêt"));
            Assert.That(item.OwnerId, Is.EqualTo(_owner.Id));
            Assert.That(item.OwnerFirstName, Is.EqualTo(_owner.FirstName));
            Assert.That(item.OwnerLastName, Is.EqualTo(_owner.LastName));
            Assert.That(item.BorrowerId, Is.EqualTo(_borrower.Id));
            Assert.That(item.BorrowerFirstName, Is.EqualTo(_borrower.FirstName));
            Assert.That(item.BorrowerLastName, Is.EqualTo(_borrower.LastName));
        });
    }

    [Test]
    public async Task ExecuteAsync_WithQuery_PassesFilterToRepository()
    {
        var filter = new ReviewFilterDto { Query = "alice", Page = 1, PageSize = 12 };
        _bookingRepositoryMock.Setup(r => r.SearchReviewsAsync(filter)).ReturnsAsync((new List<Booking>(), 0));

        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);
        await uc.ExecuteAsync(filter);

        _bookingRepositoryMock.Verify(r => r.SearchReviewsAsync(filter), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_NoResults_ReturnsEmptyList()
    {
        var filter = new ReviewFilterDto { Query = "aucunresultat", Page = 1, PageSize = 12 };
        _bookingRepositoryMock.Setup(r => r.SearchReviewsAsync(filter)).ReturnsAsync((new List<Booking>(), 0));

        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);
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
        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(null!));
    }

    [Test]
    public void ExecuteAsync_EmptyQuery_ThrowsInvalidUserFilterException()
    {
        var filter = new ReviewFilterDto { Query = " ", Page = 1, PageSize = 12 };
        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public void ExecuteAsync_QueryTooLong_ThrowsInvalidUserFilterException()
    {
        var filter = new ReviewFilterDto { Query = new string('a', 101), Page = 1, PageSize = 12 };
        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public void ExecuteAsync_InvalidPage_ThrowsInvalidUserFilterException()
    {
        var filter = new ReviewFilterDto { Page = 0, PageSize = 12 };
        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public void ExecuteAsync_PageSizeZero_ThrowsInvalidUserFilterException()
    {
        var filter = new ReviewFilterDto { Page = 1, PageSize = 0 };
        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public void ExecuteAsync_PageSizeTooLarge_ThrowsInvalidUserFilterException()
    {
        var filter = new ReviewFilterDto { Page = 1, PageSize = 101 };
        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(filter));
    }

    [Test]
    public async Task ExecuteAsync_MaxPageSize_DoesNotThrow()
    {
        var filter = new ReviewFilterDto { Page = 1, PageSize = 100 };
        _bookingRepositoryMock.Setup(r => r.SearchReviewsAsync(filter)).ReturnsAsync((new List<Booking>(), 0));

        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.DoesNotThrowAsync(() => uc.ExecuteAsync(filter));
        _bookingRepositoryMock.Verify(r => r.SearchReviewsAsync(filter), Times.Once);
        await Task.CompletedTask;
    }

    [Test]
    public async Task ExecuteAsync_MinPageSize_DoesNotThrow()
    {
        var filter = new ReviewFilterDto { Page = 1, PageSize = 1 };
        _bookingRepositoryMock.Setup(r => r.SearchReviewsAsync(filter)).ReturnsAsync((new List<Booking>(), 0));

        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.DoesNotThrowAsync(() => uc.ExecuteAsync(filter));
        _bookingRepositoryMock.Verify(r => r.SearchReviewsAsync(filter), Times.Once);
        await Task.CompletedTask;
    }

    [Test]
    public void ExecuteAsync_RepositoryNotCalled_WhenValidationFails()
    {
        var uc = new GetAllReviewsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidUserFilterException>(() => uc.ExecuteAsync(null!));
        _bookingRepositoryMock.Verify(r => r.SearchReviewsAsync(It.IsAny<ReviewFilterDto>()), Times.Never);
    }

    private static Booking CreateReviewedBooking(long id) => new()
    {
        Id = id,
        Borrower = _borrower,
        BorrowerId = _borrower.Id,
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

    private static Listing CreateListing() => new()
    {
        Id = 1,
        Title = "Perceuse",
        Details = "Perceuse sans fil",
        Owner = _owner,
        OwnerId = _owner.Id,
        Category = new Category { Id = 1, Label = "Outils" },
        CategoryId = 1,
        CreatedAt = DateTime.UtcNow.AddDays(-20),
        Status = ListingStatus.ACTIVE,
        Type = ListingType.CLASSIC,
        Depots = [DepotType.HOME],
        Timeslots = [TimeslotType.WEEKEND]
    };
}
