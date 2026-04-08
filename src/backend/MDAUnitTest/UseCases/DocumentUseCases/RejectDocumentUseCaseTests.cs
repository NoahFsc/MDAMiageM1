using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.DocumentExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.DocumentUseCases;
using Moq;

namespace MDAUnitTest.UseCases.DocumentUseCases;

[TestFixture]
public class RejectDocumentUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IDocumentRepository> _documentRepositoryMock;
    private Mock<IEmailService> _emailServiceMock;

    private static readonly User _admin = new()
    {
        Id = 1,
        Username = "admin",
        Email = "admin@mda.fr",
        FirstName = "Admin",
        LastName = "MDA",
        Status = UserStatus.ACTIVE
    };

    private static readonly User _owner = new()
    {
        Id = 2,
        Username = "owner",
        Email = "owner@test.com",
        FirstName = "John",
        LastName = "Doe",
        Status = UserStatus.ACTIVE
    };

    private static readonly RejectDocumentDto _validDto = new() { Reason = "Document illisible." };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _documentRepositoryMock = new Mock<IDocumentRepository>();
        _emailServiceMock = new Mock<IEmailService>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.DocumentRepository()).Returns(_documentRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
        _emailServiceMock.Setup(s => s.SendEmailAsync(It.IsAny<ContactRequestDto>())).Returns(Task.CompletedTask);
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id)).ReturnsAsync(_owner);
    }

    private RejectDocumentUseCase CreateUseCase() =>
        new(_repositoryFactoryMock.Object, _emailServiceMock.Object);

    private static Document CreatePendingDocument() => new()
    {
        Id = 1,
        Url = "documents/doc.pdf",
        Type = DocumentType.IDENTITY_CARD,
        Status = DocumentStatus.PENDING,
        UploadedAt = DateTime.UtcNow,
        UserId = 2
    };

    [Test]
    public async Task ExecuteAsync_PendingDocument_SetsStatusToRejectedWithReason()
    {
        var document = CreatePendingDocument();
        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _documentRepositoryMock.Setup(r => r.FindAsync(document.Id)).ReturnsAsync(document);
        _documentRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Document>())).Returns(Task.CompletedTask);

        var result = await CreateUseCase().ExecuteAsync(_admin.Id, document.Id, _validDto);

        Assert.Multiple(() =>
        {
            Assert.That(result.Status, Is.EqualTo(DocumentStatus.REJECTED));
            Assert.That(result.RejectionReason, Is.EqualTo(_validDto.Reason));
        });
    }

    [Test]
    public void ExecuteAsync_ApprovedDocument_ThrowsDocumentAlreadyApprovedException()
    {
        var document = new Document
        {
            Id = 1,
            Url = "documents/doc.pdf",
            Type = DocumentType.IDENTITY_CARD,
            Status = DocumentStatus.APPROVED,
            UploadedAt = DateTime.UtcNow,
            UserId = 2
        };

        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _documentRepositoryMock.Setup(r => r.FindAsync(document.Id)).ReturnsAsync(document);

        Assert.ThrowsAsync<DocumentAlreadyApprovedException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, document.Id, _validDto));
    }

    [Test]
    public async Task ExecuteAsync_ValidInput_CallsSaveChanges()
    {
        var document = CreatePendingDocument();
        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _documentRepositoryMock.Setup(r => r.FindAsync(document.Id)).ReturnsAsync(document);
        _documentRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Document>())).Returns(Task.CompletedTask);

        await CreateUseCase().ExecuteAsync(_admin.Id, document.Id, _validDto);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_AdminNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(99)).ReturnsAsync((User?)null);
        _documentRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(CreatePendingDocument());

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(99, 1, _validDto));
    }

    [Test]
    public void ExecuteAsync_InvalidAdminId_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(0, 1, _validDto));
    }

    [Test]
    public void ExecuteAsync_DocumentNotFound_ThrowsDocumentNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _documentRepositoryMock.Setup(r => r.FindAsync(99L)).ReturnsAsync((Document?)null);

        Assert.ThrowsAsync<DocumentNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, 99, _validDto));
    }

    [Test]
    public void ExecuteAsync_AlreadyRejectedDocument_ThrowsDocumentAlreadyRejectedException()
    {
        var document = new Document
        {
            Id = 1,
            Url = "documents/doc.pdf",
            Type = DocumentType.IDENTITY_CARD,
            Status = DocumentStatus.REJECTED,
            RejectionReason = "Document expiré.",
            UploadedAt = DateTime.UtcNow,
            UserId = 2
        };

        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _documentRepositoryMock.Setup(r => r.FindAsync(document.Id)).ReturnsAsync(document);

        Assert.ThrowsAsync<DocumentAlreadyRejectedException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, document.Id, _validDto));
    }

    [Test]
    public void ExecuteAsync_EmptyReason_ThrowsArgumentException()
    {
        var document = CreatePendingDocument();
        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _documentRepositoryMock.Setup(r => r.FindAsync(document.Id)).ReturnsAsync(document);

        Assert.ThrowsAsync<ArgumentException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, document.Id, new RejectDocumentDto { Reason = "" }));
    }

    [Test]
    public void ExecuteAsync_WhitespaceReason_ThrowsArgumentException()
    {
        var document = CreatePendingDocument();
        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _documentRepositoryMock.Setup(r => r.FindAsync(document.Id)).ReturnsAsync(document);

        Assert.ThrowsAsync<ArgumentException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, document.Id, new RejectDocumentDto { Reason = "   " }));
    }

    [Test]
    public async Task ExecuteAsync_ValidInput_SendsEmailToOwner()
    {
        var document = CreatePendingDocument();
        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _documentRepositoryMock.Setup(r => r.FindAsync(document.Id)).ReturnsAsync(document);
        _documentRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Document>())).Returns(Task.CompletedTask);

        await CreateUseCase().ExecuteAsync(_admin.Id, document.Id, _validDto);

        _emailServiceMock.Verify(s => s.SendEmailAsync(
            It.Is<ContactRequestDto>(r => r.Email == _owner.Email)), Times.Once);
    }
}
