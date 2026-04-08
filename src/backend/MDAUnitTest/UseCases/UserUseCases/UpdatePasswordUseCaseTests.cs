using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.UserUseCases;
using Moq;

namespace MDAUnitTest.UseCases.UserUseCases;

[TestFixture]
public class UpdatePasswordUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IMDAUserRepository> _mdaUserRepositoryMock;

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
    public async Task ExecuteAsync_ValidDto_ResetsPasswordSuccessfully()
    {
        var dto = new UpdatePasswordDto
        {
            Email           = "lucas@gmail.com",
            Token           = "valid-token",
            NewPassword     = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        };

        var mdaUserMock = new Mock<IMDAUser>();
        _mdaUserRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(mdaUserMock.Object);
        _mdaUserRepositoryMock
            .Setup(r => r.ResetPasswordAsync(mdaUserMock.Object, dto.Token, dto.NewPassword))
            .ReturnsAsync(true);

        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(dto);

        _mdaUserRepositoryMock.Verify(
            r => r.ResetPasswordAsync(mdaUserMock.Object, dto.Token, dto.NewPassword),
            Times.Once
        );
    }

    [Test]
    public void ExecuteAsync_UnknownEmail_ThrowsUserNotFoundException()
    {
        var dto = new UpdatePasswordDto
        {
            Email           = "unknown@gmail.com",
            Token           = "some-token",
            NewPassword     = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        };

        _mdaUserRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((IMDAUser?)null);

        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_InvalidToken_ThrowsInvalidTokenException()
    {
        var dto = new UpdatePasswordDto
        {
            Email           = "lucas@gmail.com",
            Token           = "expired-or-invalid-token",
            NewPassword     = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        };

        var mdaUserMock = new Mock<IMDAUser>();
        _mdaUserRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(mdaUserMock.Object);
        _mdaUserRepositoryMock
            .Setup(r => r.ResetPasswordAsync(mdaUserMock.Object, dto.Token, dto.NewPassword))
            .ReturnsAsync(false);

        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidTokenException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_PasswordMismatch_ThrowsArgumentException()
    {
        var dto = new UpdatePasswordDto
        {
            Email           = "lucas@gmail.com",
            Token           = "valid-token",
            NewPassword     = "NewPassword123!",
            ConfirmPassword = "DifferentPassword!"
        };

        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ArgumentException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_NullDto_ThrowsArgumentNullException()
    {
        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() => uc.ExecuteAsync(null!));
    }

    [Test]
    public void ExecuteAsync_NullEmail_ThrowsArgumentNullException()
    {
        var dto = new UpdatePasswordDto
        {
            Email           = null!,
            Token           = "valid-token",
            NewPassword     = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        };

        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_NullToken_ThrowsArgumentNullException()
    {
        var dto = new UpdatePasswordDto
        {
            Email           = "lucas@gmail.com",
            Token           = null!,
            NewPassword     = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        };

        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_NullNewPassword_ThrowsArgumentNullException()
    {
        var dto = new UpdatePasswordDto
        {
            Email           = "lucas@gmail.com",
            Token           = "valid-token",
            NewPassword     = null!,
            ConfirmPassword = "NewPassword123!"
        };

        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ArgumentNullException>(() => uc.ExecuteAsync(dto));
    }

    [Test]
    public async Task ExecuteAsync_TokenWithSpecialChars_DecodesBeforeReset()
    {
        // Arrange : token URL-encodé comme il arrive depuis le lien email
        var rawToken    = "token with spaces/and+chars";
        var encodedToken = Uri.EscapeDataString(rawToken);

        var dto = new UpdatePasswordDto
        {
            Email           = "lucas@gmail.com",
            Token           = encodedToken,
            NewPassword     = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        };

        var mdaUserMock = new Mock<IMDAUser>();
        _mdaUserRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(mdaUserMock.Object);
        // Le use case doit décoder le token avant d'appeler ResetPasswordAsync
        _mdaUserRepositoryMock
            .Setup(r => r.ResetPasswordAsync(mdaUserMock.Object, rawToken, dto.NewPassword))
            .ReturnsAsync(true);

        var uc = new UpdatePasswordUseCase(_repositoryFactoryMock.Object);

        // Act
        await uc.ExecuteAsync(dto);

        // Assert
        _mdaUserRepositoryMock.Verify(
            r => r.ResetPasswordAsync(mdaUserMock.Object, rawToken, dto.NewPassword),
            Times.Once
        );
    }
}
