using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.DocumentUseCases;
using Moq;

namespace MDAUnitTest.UseCases.DocumentUseCases;

[TestFixture]
public class GetUserDocumentsUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IDocumentRepository> _documentRepositoryMock;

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

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.DocumentRepository()).Returns(_documentRepositoryMock.Object);
    }

    private GetUserDocumentsUseCase CreateUseCase() =>
        new(_repositoryFactoryMock.Object);

    [Test]
    public async Task ExecuteAsync_ValidUser_ReturnsDocuments()
    {
        var documents = new List<Document>
        {
            new() { Id = 1, Url = "documents/doc1.pdf", Type = DocumentType.IDENTITY_CARD, Status = DocumentStatus.APPROVED, UploadedAt = DateTime.UtcNow, UserId = _user.Id },
            new() { Id = 2, Url = "documents/doc2.pdf", Type = DocumentType.PROOF_OF_ADDRESS, Status = DocumentStatus.PENDING, UploadedAt = DateTime.UtcNow, UserId = _user.Id }
        };

        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        _documentRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Document, bool>>>()))
            .ReturnsAsync(documents);

        var result = await CreateUseCase().ExecuteAsync(_user.Id);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ExecuteAsync_UserWithNoDocuments_ReturnsEmptyList()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(_user.Id)).ReturnsAsync(_user);
        _documentRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Document, bool>>>()))
            .ReturnsAsync([]);

        var result = await CreateUseCase().ExecuteAsync(_user.Id);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(99)).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(99));
    }

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(0));
    }
}
