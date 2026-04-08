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
public class UpdateUserUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IGeoCodingService> _geoCodingServiceMock;
    private Mock<IEmailService> _emailServiceMock;

    private static User CreateUser() => new()
    {
        Id = 1,
        Username = "testuser",
        Email = "test@example.com",
        FirstName = "Test",
        LastName = "User",
        Phone = "0601020304",
        City = "Amiens",
        Status = UserStatus.PENDING
    };


    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _geoCodingServiceMock = new Mock<IGeoCodingService>();
        _emailServiceMock = new Mock<IEmailService>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);

        // Par défaut, le géocodage retourne (0, 0)
        _geoCodingServiceMock
            .Setup(s => s.GeocodeAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
            .ReturnsAsync((0.0, 0.0));

        // Par défaut, l'envoi d'email ne fait rien
        _emailServiceMock
            .Setup(s => s.SendEmailAsync(It.IsAny<ContactRequestDto>()))
            .Returns(Task.CompletedTask);
    }

    [Test]
    public async Task ExecuteAsync_ValidUpdate_ReturnsUpdatedUser()
    {
        var dto = new UpdateUserDto { FirstName = "Updated", LastName = "Name" };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreateUser());
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object);

        var result = await uc.ExecuteAsync(1L, dto);

        Assert.Multiple(() =>
        {
            Assert.That(result.FirstName, Is.EqualTo("Updated"));
            Assert.That(result.LastName, Is.EqualTo("Name"));
            Assert.That(result.Username, Is.EqualTo("testuser"));
            Assert.That(result.Email, Is.EqualTo("test@example.com"));
        });
    }

    [Test]
    public async Task ExecuteAsync_PartialUpdate_KeepsExistingValues()
    {
        var dto = new UpdateUserDto { FirstName = "Updated" };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreateUser());
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object);

        var result = await uc.ExecuteAsync(1L, dto);

        Assert.Multiple(() =>
        {
            Assert.That(result.FirstName, Is.EqualTo("Updated"));
            Assert.That(result.LastName, Is.EqualTo("User"));
            Assert.That(result.Phone, Is.EqualTo("0601020304"));
            Assert.That(result.City, Is.EqualTo("Amiens"));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidUpdate_CallsSaveChanges()
    {
        var dto = new UpdateUserDto { FirstName = "Updated" };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreateUser());
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object);

        await uc.ExecuteAsync(1L, dto);

        _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_NonExistentUser_ThrowsUserNotFoundException()
    {
        var dto = new UpdateUserDto { FirstName = "Updated" };
        _userRepositoryMock.Setup(r => r.FindAsync(999L)).ReturnsAsync((User?)null);

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(999L, dto));
    }


    [Test]
    public void ExecuteAsync_NullDto_ThrowsArgumentNullException()
    {
        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() => uc.ExecuteAsync(1L, null!));
    }

    [Test]
    public async Task ExecuteAsync_AdminUpdatesStatus_StatusIsUpdated()
    {
        var dto = new UpdateUserDto { Status = UserStatus.BLOCKED };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreateUser());
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object);

        var result = await uc.ExecuteAsync(1L, dto, isAdmin: true);

        Assert.That(result.Status, Is.EqualTo(UserStatus.BLOCKED));
    }

    [Test]
    public void ExecuteAsync_NonAdminUpdatesStatus_ThrowsUnauthorizedAccessException()
    {
        var dto = new UpdateUserDto { Status = UserStatus.BLOCKED };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreateUser());

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object);

        Assert.ThrowsAsync<UnauthorizedAccessException>(() => uc.ExecuteAsync(1L, dto, isAdmin: false));
    }

    [Test]
    public async Task ExecuteAsync_AdminUpdatesStatusAndFields_BothAreUpdated()
    {
        var dto = new UpdateUserDto { FirstName = "AdminUpdated", Status = UserStatus.ACTIVE };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreateUser());
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object);

        var result = await uc.ExecuteAsync(1L, dto, isAdmin: true);

        Assert.Multiple(() =>
        {
            Assert.That(result.FirstName, Is.EqualTo("AdminUpdated"));
            Assert.That(result.Status, Is.EqualTo(UserStatus.ACTIVE));
        });
    }

    [Test]
    public async Task ExecuteAsync_AdminUpdate_SendsNotificationEmail()
    {
        var dto = new UpdateUserDto { Status = UserStatus.ACTIVE };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreateUser());
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);

        await uc.ExecuteAsync(1L, dto, isAdmin: true);

        _emailServiceMock.Verify(s => s.SendEmailAsync(
            It.Is<ContactRequestDto>(r =>
                r.Email == "test@example.com" &&
                r.Object.Contains("modifié"))),
            Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_NonAdminUpdate_DoesNotSendEmail()
    {
        var dto = new UpdateUserDto { FirstName = "Updated" };
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreateUser());
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var uc = new UpdateUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);

        await uc.ExecuteAsync(1L, dto, isAdmin: false);

        _emailServiceMock.Verify(s => s.SendEmailAsync(It.IsAny<ContactRequestDto>()), Times.Never);
    }
}
