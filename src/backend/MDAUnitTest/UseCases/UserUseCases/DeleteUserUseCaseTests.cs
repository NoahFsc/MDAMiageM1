using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.UserUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UserUseCases;

[TestFixture]
public class DeleteUserUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IMDAUserRepository> _mdaUserRepositoryMock;
    private Mock<IEmailService> _emailServiceMock;

    private static readonly User _activeUser = new()
    {
        Id = 1,
        Username = "testuser",
        Email = "test@example.com",
        FirstName = "Test",
        LastName = "User",
        Status = UserStatus.PENDING
    };

    private static readonly DeleteUserDto _validDto = new() { Password = "correctPassword" };

    private readonly Mock<IMDAUser> _mdaUserMock = new();

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _mdaUserRepositoryMock = new Mock<IMDAUserRepository>();
        _emailServiceMock = new Mock<IEmailService>();
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MDAUserRepository()).Returns(_mdaUserRepositoryMock.Object);
        _mdaUserRepositoryMock.Setup(r => r.FindByEmailAsync(_activeUser.Email)).ReturnsAsync(_mdaUserMock.Object);
        _mdaUserRepositoryMock.Setup(r => r.CheckPasswordAsync(_mdaUserMock.Object, _validDto.Password))
            .ReturnsAsync(true);

        // Par défaut, l'envoi d'email ne fait rien
        _emailServiceMock
            .Setup(s => s.SendEmailAsync(It.IsAny<ContactRequestDto>()))
            .Returns(Task.CompletedTask);
    }

    [Test]
    public async Task ExecuteAsync_ActiveUser_SetsStatusToDeleted()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(1L, _validDto);

        _userRepositoryMock.Verify(r => r.UpdateAsync(
            It.Is<User>(u => u.Status == UserStatus.BLOCKED && u.Id == 1)), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ActiveUser_DoesNotCallDeleteAsync()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(1L, _validDto);

        _userRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<User>()), Times.Never);
        _userRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<long>()), Times.Never);
    }

    [Test]
    public async Task ExecuteAsync_ActiveUser_CallsSaveChanges()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(1L, _validDto);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_NonExistentUser_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(999L)).ReturnsAsync((User?)null);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(999L, _validDto));
    }

    [Test]
    public void ExecuteAsync_WrongPassword_ThrowsInvalidCredentialsException()
    {
        var wrongDto = new DeleteUserDto { Password = "wrongPassword" };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _mdaUserRepositoryMock.Setup(r => r.CheckPasswordAsync(_mdaUserMock.Object, wrongDto.Password))
            .ReturnsAsync(false);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidCredentialsException>(() => uc.ExecuteAsync(1L, wrongDto));
    }

    [Test]
    public async Task ExecuteAsync_Admin_SkipsPasswordCheck()
    {
        var dto = new DeleteUserDto { Password = string.Empty };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(1L, dto, isAdmin: true);

        _mdaUserRepositoryMock.Verify(r => r.CheckPasswordAsync(It.IsAny<IMDAUser>(), It.IsAny<string>()), Times.Never);
        _userRepositoryMock.Verify(r => r.UpdateAsync(
            It.Is<User>(u => u.Status == UserStatus.BLOCKED)), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_Admin_BlocksUserWithoutPassword()
    {
        var dto = new DeleteUserDto { Password = string.Empty };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(1L, dto, isAdmin: true);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_AdminDelete_SendsNotificationEmail()
    {
        var dto = new DeleteUserDto { Password = string.Empty };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object, _emailServiceMock.Object);

        await uc.ExecuteAsync(1L, dto, isAdmin: true);

        _emailServiceMock.Verify(s => s.SendEmailAsync(
            It.Is<ContactRequestDto>(r =>
                r.Email == _activeUser.Email &&
                r.Object.Contains("suspendu"))),
            Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_NonAdminDelete_DoesNotSendEmail()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_activeUser);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new DeleteUserUseCase(_repositoryFactoryMock.Object, _emailServiceMock.Object);

        await uc.ExecuteAsync(1L, _validDto, isAdmin: false);

        _emailServiceMock.Verify(s => s.SendEmailAsync(It.IsAny<ContactRequestDto>()), Times.Never);
    }
}
