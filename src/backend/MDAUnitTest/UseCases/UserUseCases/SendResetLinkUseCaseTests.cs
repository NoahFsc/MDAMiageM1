using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Services;
using MDADomain.UseCases.UserUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UserUseCases;

[TestFixture]
public class SendResetLinkUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IMDAUserRepository> _mdaUserRepositoryMock;
    private Mock<IEmailService> _emailServiceMock;

    private static readonly User _user = new()
    {
        Id = 1,
        Username = "lucas",
        Email = "lucas@gmail.com",
        FirstName = "Lucas",
        LastName = "Dupont"
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _mdaUserRepositoryMock = new Mock<IMDAUserRepository>();
        _emailServiceMock = new Mock<IEmailService>();
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MDAUserRepository()).Returns(_mdaUserRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidEmail_SendsResetEmail()
    {
        var dto = new SendResetLinkDto { Email = "lucas@gmail.com" };
        var frontendUrl = "https://app.example.com";
        var token = "reset-token-abc";

        var mdaUserMock = new Mock<IMDAUser>();
        mdaUserMock.SetupGet(u => u.User).Returns(_user);

        _mdaUserRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(mdaUserMock.Object);
        _mdaUserRepositoryMock
            .Setup(r => r.GeneratePasswordResetTokenAsync(mdaUserMock.Object))
            .ReturnsAsync(token);
        _emailServiceMock
            .Setup(s => s.SendEmailAsync(It.IsAny<ContactRequestDto>()))
            .Returns(Task.CompletedTask);

        var uc = new SendResetLinkUseCase(_repositoryFactoryMock.Object, _emailServiceMock.Object);

        await uc.ExecuteAsync(dto, frontendUrl);

        _emailServiceMock.Verify(
            s => s.SendEmailAsync(It.Is<ContactRequestDto>(r =>
                r.Email == _user.Email &&
                r.Message.Contains(Uri.EscapeDataString(token)) &&
                r.Message.Contains(Uri.EscapeDataString(dto.Email))
            )),
            Times.Once
        );
    }

    [Test]
    public async Task ExecuteAsync_UnknownEmail_DoesNotSendEmail()
    {
        var dto = new SendResetLinkDto { Email = "unknown@gmail.com" };
        var frontendUrl = "https://app.example.com";

        _mdaUserRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((IMDAUser?)null);

        var uc = new SendResetLinkUseCase(_repositoryFactoryMock.Object, _emailServiceMock.Object);

        await uc.ExecuteAsync(dto, frontendUrl);

        _emailServiceMock.Verify(s => s.SendEmailAsync(It.IsAny<ContactRequestDto>()), Times.Never);
    }

    [Test]
    public void ExecuteAsync_NullDto_ThrowsArgumentNullException()
    {
        var uc = new SendResetLinkUseCase(_repositoryFactoryMock.Object, _emailServiceMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() =>
            uc.ExecuteAsync(null!, "https://app.example.com"));
    }

    [Test]
    public void ExecuteAsync_NullEmail_ThrowsArgumentNullException()
    {
        var dto = new SendResetLinkDto { Email = null! };
        var uc = new SendResetLinkUseCase(_repositoryFactoryMock.Object, _emailServiceMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() =>
            uc.ExecuteAsync(dto, "https://app.example.com"));
    }

    [Test]
    public void ExecuteAsync_NullFrontendUrl_ThrowsArgumentNullException()
    {
        var dto = new SendResetLinkDto { Email = "lucas@gmail.com" };
        var uc = new SendResetLinkUseCase(_repositoryFactoryMock.Object, _emailServiceMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() =>
            uc.ExecuteAsync(dto, null!));
    }
}
