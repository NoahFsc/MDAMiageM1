using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.DocumentExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.DocumentUseCases;
using Moq;
using Microsoft.AspNetCore.Http;

namespace MDAUnitTest.UseCases.DocumentUseCases;

[TestFixture]
public class CreateDocumentUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IDocumentRepository> _documentRepositoryMock;
    private Mock<IFileService> _fileServiceMock;

    private static readonly User _user = new()
    {
        Id = 1,
        Username = "user",
        Email = "user@test.com",
        FirstName = "John",
        LastName = "Doe",
        Status = UserStatus.ACTIVE
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _documentRepositoryMock = new Mock<IDocumentRepository>();
        _fileServiceMock = new Mock<IFileService>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.DocumentRepository()).Returns(_documentRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        _documentRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Document, bool>>>()))
            .ReturnsAsync(new List<Document>());
    }

    private CreateDocumentUseCase CreateUseCase() =>
        new(_repositoryFactoryMock.Object, _fileServiceMock.Object);

    private static Mock<IFormFile> CreateValidFileMock()
    {
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("document.pdf");
        fileMock.Setup(f => f.Length).Returns(1024);
        fileMock.Setup(f => f.ContentType).Returns("application/pdf");
        return fileMock;
    }

    [Test]
    public async Task ExecuteAsync_ValidInput_ReturnsCreatedDocument()
    {
        var file = CreateValidFileMock().Object;
        var dto = new CreateDocumentDto { Type = DocumentType.IDENTITY_CARD };

        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        _fileServiceMock.Setup(s => s.IsValidDocument(file)).Returns(true);
        _fileServiceMock.Setup(s => s.UploadDocumentAsync(file)).ReturnsAsync("documents/test.pdf");
        _documentRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Document>()))
            .ReturnsAsync((Document d) => d);

        var result = await CreateUseCase().ExecuteAsync(_user.Id, file, dto);

        Assert.Multiple(() =>
        {
            Assert.That(result.UserId, Is.EqualTo(_user.Id));
            Assert.That(result.Type, Is.EqualTo(DocumentType.IDENTITY_CARD));
            Assert.That(result.Status, Is.EqualTo(DocumentStatus.PENDING));
            Assert.That(result.Url, Is.EqualTo("documents/test.pdf"));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidInput_CallsSaveChanges()
    {
        var file = CreateValidFileMock().Object;
        var dto = new CreateDocumentDto { Type = DocumentType.IDENTITY_CARD };

        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        _fileServiceMock.Setup(s => s.IsValidDocument(file)).Returns(true);
        _fileServiceMock.Setup(s => s.UploadDocumentAsync(file)).ReturnsAsync("documents/test.pdf");
        _documentRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Document>()))
            .ReturnsAsync((Document d) => d);

        await CreateUseCase().ExecuteAsync(_user.Id, file, dto);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        var file = CreateValidFileMock().Object;
        var dto = new CreateDocumentDto { Type = DocumentType.IDENTITY_CARD };

        _userRepositoryMock.Setup(r => r.FindAsync(99)).ReturnsAsync((User?)null);
        _fileServiceMock.Setup(s => s.IsValidDocument(file)).Returns(true);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(99, file, dto));
    }

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        var file = CreateValidFileMock().Object;
        var dto = new CreateDocumentDto { Type = DocumentType.IDENTITY_CARD };

        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);
        _fileServiceMock.Setup(s => s.IsValidDocument(file)).Returns(true);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(0, file, dto));
    }

    [Test]
    public void ExecuteAsync_InvalidFile_ThrowsInvalidDocumentFileException()
    {
        var file = CreateValidFileMock().Object;
        var dto = new CreateDocumentDto { Type = DocumentType.IDENTITY_CARD };

        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        _fileServiceMock.Setup(s => s.IsValidDocument(file)).Returns(false);

        Assert.ThrowsAsync<InvalidDocumentFileException>(() =>
            CreateUseCase().ExecuteAsync(_user.Id, file, dto));
    }

    [Test]
    public async Task ExecuteAsync_WithoutFileService_UsesUrlFromDto()
    {
        var dto = new CreateDocumentDto
        {
            Type = DocumentType.PROOF_OF_ADDRESS,
            Url = "documents/seeded.pdf",
            Status = DocumentStatus.APPROVED,
            UploadedAt = DateTime.UtcNow.AddDays(-5)
        };

        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        _documentRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Document>()))
            .ReturnsAsync((Document d) => d);

        var ucWithoutFileService = new CreateDocumentUseCase(_repositoryFactoryMock.Object);
        var result = await ucWithoutFileService.ExecuteAsync(_user.Id, null, dto);

        Assert.Multiple(() =>
        {
            Assert.That(result.Url, Is.EqualTo("documents/seeded.pdf"));
            Assert.That(result.Status, Is.EqualTo(DocumentStatus.APPROVED));
            Assert.That(result.Type, Is.EqualTo(DocumentType.PROOF_OF_ADDRESS));
        });
        _fileServiceMock.Verify(s => s.UploadDocumentAsync(It.IsAny<IFormFile>()), Times.Never);
    }

    [Test]
    public void ExecuteAsync_WithoutFileServiceAndNoUrl_ThrowsInvalidOperationException()
    {
        var dto = new CreateDocumentDto { Type = DocumentType.IDENTITY_CARD };

        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);

        var ucWithoutFileService = new CreateDocumentUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidOperationException>(() =>
            ucWithoutFileService.ExecuteAsync(_user.Id, null, dto));
    }
}
