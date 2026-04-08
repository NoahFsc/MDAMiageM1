using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.UserUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UserUseCases;

[TestFixture]
public class LoginUserUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IMDAUserRepository> _mdaUserRepositoryMock;

    private static readonly User _activeUser = new()
    {
        Id = 1,
        Username = "testuser",
        Email = "test@example.com",
        FirstName = "Test",
        LastName = "User",
        Status = UserStatus.PENDING
    };

    private static readonly User _blockedUser = new()
    {
        Id = 2,
        Username = "blocked",
        Email = "blocked@example.com",
        FirstName = "Blocked",
        LastName = "User",
        Status = UserStatus.BLOCKED
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _mdaUserRepositoryMock = new Mock<IMDAUserRepository>();
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MDAUserRepository()).Returns(_mdaUserRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidCredentials_ReturnsUser()
    {
        var dto = new LoginUserDto { Email = "test@example.com", Password = "Password123" };
        _userRepositoryMock.Setup(r => r.FindByEmailAsync(dto.Email)).ReturnsAsync(_activeUser);
        _mdaUserRepositoryMock.Setup(r => r.FindByEmailAsync(dto.Email)).ReturnsAsync(Mock.Of<IMDAUser>());
        _mdaUserRepositoryMock.Setup(r => r.CheckPasswordAsync(It.IsAny<IMDAUser>(), dto.Password)).ReturnsAsync(true);

        var uc = new LoginUserUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(dto);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(_activeUser.Id));
            Assert.That(result.Username, Is.EqualTo(_activeUser.Username));
        });
    }

    [Test]
    public void ExecuteAsync_UnknownEmail_ThrowsInvalidCredentialsException()
    {
        var dto = new LoginUserDto { Email = "unknown@example.com", Password = "Password123" };
        _userRepositoryMock.Setup(r => r.FindByEmailAsync(dto.Email)).ReturnsAsync((User?)null);

        var uc = new LoginUserUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidCredentialsException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_WrongPassword_ThrowsInvalidCredentialsException()
    {
        var dto = new LoginUserDto { Email = "test@example.com", Password = "WrongPassword" };
        _userRepositoryMock.Setup(r => r.FindByEmailAsync(dto.Email)).ReturnsAsync(_activeUser);
        _mdaUserRepositoryMock.Setup(r => r.FindByEmailAsync(dto.Email)).ReturnsAsync(Mock.Of<IMDAUser>());
        _mdaUserRepositoryMock.Setup(r => r.CheckPasswordAsync(It.IsAny<IMDAUser>(), dto.Password)).ReturnsAsync(false);

        var uc = new LoginUserUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidCredentialsException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_BlockedAccount_ThrowsUserBlockedException()
    {
        var dto = new LoginUserDto { Email = "blocked@example.com", Password = "Password123" };
        _userRepositoryMock.Setup(r => r.FindByEmailAsync(dto.Email)).ReturnsAsync(_blockedUser);

        var uc = new LoginUserUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserBlockedException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_NullDto_ThrowsArgumentNullException()
    {
        var uc = new LoginUserUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() => uc.ExecuteAsync(null!));
    }
}
