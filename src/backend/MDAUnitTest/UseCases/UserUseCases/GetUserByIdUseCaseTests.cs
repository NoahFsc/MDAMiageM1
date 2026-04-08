using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.UserUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UserUseCases;

[TestFixture]
public class GetUserByIdUseCaseTests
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
        Status = UserStatus.PENDING,
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);
        _bookingRepositoryMock.Setup(r => r.GetAverageRatingForUserAsync(It.IsAny<long>())).ReturnsAsync((double?)null);
    }

    [Test]
    public async Task ExecuteAsync_UserExists_ReturnsUserPublicDto()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        var useCase = new GetUserByIdUseCase(_repositoryFactoryMock.Object);

        var result = await useCase.ExecuteAsync(_user.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(_user.Id));
        Assert.That(result.Username, Is.EqualTo(_user.Username));
        Assert.That(result.FirstName, Is.EqualTo(_user.FirstName));
        Assert.That(result.LastName, Is.EqualTo(_user.LastName));
        Assert.That(result.Phone, Is.EqualTo(_user.Phone));
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User)null!);
        var useCase = new GetUserByIdUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(async () =>
            await useCase.ExecuteAsync(999));
    }
}
