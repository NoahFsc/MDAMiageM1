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
public class RegisterUserUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IMDAUserRepository> _mdaUserRepositoryMock;
    private Mock<IGeoCodingService> _geoCodingServiceMock;
    private Mock<IEmailService> _emailServiceMock;

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _mdaUserRepositoryMock = new Mock<IMDAUserRepository>();
        _geoCodingServiceMock = new Mock<IGeoCodingService>();
        _emailServiceMock = new Mock<IEmailService>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MDAUserRepository()).Returns(_mdaUserRepositoryMock.Object);

        // Par défaut, le géocodage retourne les coordonnées d'Amiens centre
        _geoCodingServiceMock
            .Setup(s => s.GeocodeAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
            .ReturnsAsync((49.8942, 2.2957));

        // Par défaut, l'envoi d'email ne fait rien
        _emailServiceMock
            .Setup(s => s.SendEmailAsync(It.IsAny<ContactRequestDto>()))
            .Returns(Task.CompletedTask);
    }


    private static RegisterUserDto CreateValidDto() => new()
    {
        Username = "testuser",
        Email = "test@example.com",
        Password = "Password123",
        FirstName = "Test",
        LastName = "User"
    };

    [Test]
    public async Task ExecuteAsync_ValidDto_ReturnsCreatedUser()
    {
        var dto = CreateValidDto();
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.UsernameExistsAsync(dto.Username)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);
        _mdaUserRepositoryMock.Setup(r => r.AddUserAsync(dto.Email, dto.Username, dto.Password, It.IsAny<User>()))
            .ReturnsAsync(Mock.Of<IMDAUser>());

        var uc = new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);
        var result = await uc.ExecuteAsync(dto);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Username, Is.EqualTo(dto.Username));
            Assert.That(result.Email, Is.EqualTo(dto.Email));
            Assert.That(result.FirstName, Is.EqualTo(dto.FirstName));
            Assert.That(result.LastName, Is.EqualTo(dto.LastName));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidDto_CallsSaveChanges()
    {
        var dto = CreateValidDto();
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.UsernameExistsAsync(dto.Username)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);
        _mdaUserRepositoryMock.Setup(r => r.AddUserAsync(dto.Email, dto.Username, dto.Password, It.IsAny<User>()))
            .ReturnsAsync(Mock.Of<IMDAUser>());

        var uc = new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);
        await uc.ExecuteAsync(dto);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Exactly(2));
    }

    [Test]
    public async Task ExecuteAsync_ValidDto_CreatesMdaUser()
    {
        var dto = CreateValidDto();
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.UsernameExistsAsync(dto.Username)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);
        _mdaUserRepositoryMock.Setup(r => r.AddUserAsync(dto.Email, dto.Username, dto.Password, It.IsAny<User>()))
            .ReturnsAsync(Mock.Of<IMDAUser>());

        var uc = new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);
        await uc.ExecuteAsync(dto);

        _mdaUserRepositoryMock.Verify(r => r.AddUserAsync(dto.Email, dto.Username, dto.Password, It.IsAny<User>()),
            Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ValidDto_StatusIsPending()
    {
        var dto = CreateValidDto();
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.UsernameExistsAsync(dto.Username)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);
        _mdaUserRepositoryMock.Setup(r => r.AddUserAsync(dto.Email, dto.Username, dto.Password, It.IsAny<User>()))
            .ReturnsAsync(Mock.Of<IMDAUser>());

        var uc = new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);
        var result = await uc.ExecuteAsync(dto);

        Assert.That(result.Status, Is.EqualTo(UserStatus.PENDING));
    }

    [Test]
    public async Task ExecuteAsync_ValidDto_StoresGeocodedCoordinates()
    {
        var dto = new RegisterUserDto
        {
            Username   = "testuser",
            Email      = "test@example.com",
            Password   = "Password123",
            FirstName  = "Test",
            LastName   = "User",
            Street     = "14 rue de la Paix",
            City       = "Amiens",
            PostalCode = "80000"
        };
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.UsernameExistsAsync(dto.Username)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);
        _mdaUserRepositoryMock.Setup(r => r.AddUserAsync(dto.Email, dto.Username, dto.Password, It.IsAny<User>()))
            .ReturnsAsync(Mock.Of<IMDAUser>());

        _geoCodingServiceMock
            .Setup(s => s.GeocodeAsync(dto.Street, dto.City, dto.PostalCode))
            .ReturnsAsync((49.8942, 2.2957));

        var uc = new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);
        var result = await uc.ExecuteAsync(dto);

        Assert.That(result.Latitude, Is.EqualTo(49.8942));
        Assert.That(result.Longitude, Is.EqualTo(2.2957));
    }

    [Test]
    public async Task ExecuteAsync_ValidDto_StoresNullCoordinatesWhenGeocodingFails()
    {
        var dto = CreateValidDto();
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.UsernameExistsAsync(dto.Username)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);
        _mdaUserRepositoryMock.Setup(r => r.AddUserAsync(dto.Email, dto.Username, dto.Password, It.IsAny<User>()))
            .ReturnsAsync(Mock.Of<IMDAUser>());

        // Simule un échec de géocodage : le service retourne (0, 0) (adresse introuvable)
        _geoCodingServiceMock
            .Setup(s => s.GeocodeAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
            .ReturnsAsync((0.0, 0.0));

        var uc = new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);
        var result = await uc.ExecuteAsync(dto);

        Assert.That(result.Latitude, Is.EqualTo(0));
        Assert.That(result.Longitude, Is.EqualTo(0));
    }

    [Test]
    public void ExecuteAsync_DuplicateEmail_ThrowsDuplicateEmailException()
    {
        var dto = CreateValidDto();
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(true);

        Assert.ThrowsAsync<DuplicateEmailException>(() =>
            new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object).ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_DuplicateUsername_ThrowsDuplicateUsernameException()
    {
        var dto = CreateValidDto();
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.UsernameExistsAsync(dto.Username)).ReturnsAsync(true);

        Assert.ThrowsAsync<DuplicateUsernameException>(() =>
            new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object).ExecuteAsync(dto));
    }

    [Test]
    public void ExecuteAsync_NullDto_ThrowsArgumentNullException()
    {
        Assert.ThrowsAsync<ArgumentNullException>(() =>
            new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object).ExecuteAsync(null!));
    }

    [Test]
    public async Task ExecuteAsync_ValidDto_SendsWelcomeEmail()
    {
        var dto = CreateValidDto();
        _userRepositoryMock.Setup(r => r.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.UsernameExistsAsync(dto.Username)).ReturnsAsync(false);
        _userRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);
        _mdaUserRepositoryMock.Setup(r => r.AddUserAsync(dto.Email, dto.Username, dto.Password, It.IsAny<User>()))
            .ReturnsAsync(Mock.Of<IMDAUser>());

        var uc = new RegisterUserUseCase(_repositoryFactoryMock.Object, _geoCodingServiceMock.Object, _emailServiceMock.Object);
        await uc.ExecuteAsync(dto);

        _emailServiceMock.Verify(s => s.SendEmailAsync(
            It.Is<ContactRequestDto>(r =>
                r.Email == dto.Email &&
                r.Object.Contains("Bienvenue"))),
            Times.Once);
    }
}
