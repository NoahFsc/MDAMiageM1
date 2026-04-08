using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.UserUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UserUseCases;

[TestFixture]
public class GetUserProfileUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;

    private static readonly User _activeUser = new()
    {
        Id = 1,
        Username = "testuser",
        Email = "test@example.com",
        FirstName = "Test",
        LastName = "User",
        Phone = "0601020304",
        Street = "14 rue Test",
        City = "Amiens",
        PostalCode = "80000",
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
    public async Task ExecuteAsync_ExistingActiveUser_ReturnsProfileDto()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        var uc = new GetUserProfileUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(1L);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(1));
            Assert.That(result.Username, Is.EqualTo("testuser"));
            Assert.That(result.AvatarPhotoUrl, Is.Null);
        });
    }

    [Test]
    public async Task ExecuteAsync_UserWithoutAvatar_ReturnsNullAvatarUrl()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        var uc = new GetUserProfileUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(1L);

        Assert.That(result.AvatarPhotoUrl, Is.Null);
    }

    [Test]
    public void ExecuteAsync_NonExistentUser_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(999L)).ReturnsAsync((User?)null);
        var uc = new GetUserProfileUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(999L));
    }

    [Test]
    public async Task ExecuteAsync_UserWithAverage_ReturnsAverageRating()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _bookingRepositoryMock
            .Setup(r => r.GetAverageRatingForUserAsync(1L))
            .ReturnsAsync(4.2);
        var uc = new GetUserProfileUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(1L);

        Assert.That(result.AverageRating, Is.EqualTo(4.2));
    }

    [Test]
    public async Task ExecuteAsync_UserWithNoRatings_ReturnsNullAverageRating()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _bookingRepositoryMock
            .Setup(r => r.GetAverageRatingForUserAsync(1L))
            .ReturnsAsync((double?)null);
        var uc = new GetUserProfileUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(1L);

        Assert.That(result.AverageRating, Is.Null);
    }
}
