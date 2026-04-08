using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.UserUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UserUseCases;

[TestFixture]
public class GetUserAccountUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;

    private static readonly User _user = new()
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

    private GetUserAccountUseCase CreateUseCase() => new(_repositoryFactoryMock.Object);

    [Test]
    public async Task ExecuteAsync_ExistingUser_ReturnsUserAccountDto()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);

        var result = await CreateUseCase().ExecuteAsync(_user.Id);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(1));
            Assert.That(result.Username, Is.EqualTo("testuser"));
            Assert.That(result.Email, Is.EqualTo("test@example.com"));
            Assert.That(result.FirstName, Is.EqualTo("Test"));
            Assert.That(result.LastName, Is.EqualTo("User"));
            Assert.That(result.Phone, Is.EqualTo("0601020304"));
            Assert.That(result.Street, Is.EqualTo("14 rue Test"));
            Assert.That(result.City, Is.EqualTo("Amiens"));
            Assert.That(result.PostalCode, Is.EqualTo("80000"));
            Assert.That(result.Status, Is.EqualTo(UserStatus.PENDING));
            Assert.That(result.AvatarPhotoUrl, Is.Null);
        });
    }

    [Test]
    public async Task ExecuteAsync_UserWithAverage_ReturnsAverageRating()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        _bookingRepositoryMock
            .Setup(r => r.GetAverageRatingForUserAsync(_user.Id))
            .ReturnsAsync(4.5);

        var result = await CreateUseCase().ExecuteAsync(_user.Id);

        Assert.That(result.AverageRating, Is.EqualTo(4.5));
    }

    [Test]
    public async Task ExecuteAsync_UserWithNoRatings_ReturnsNullAverageRating()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        _bookingRepositoryMock
            .Setup(r => r.GetAverageRatingForUserAsync(_user.Id))
            .ReturnsAsync((double?)null);

        var result = await CreateUseCase().ExecuteAsync(_user.Id);

        Assert.That(result.AverageRating, Is.Null);
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(99L)).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() => CreateUseCase().ExecuteAsync(99L));
    }
}
