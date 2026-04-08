using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.AdminUseCases;
using Moq;

namespace MDAUnitTest.UseCases.AdminUseCases;

[TestFixture]
public class CreateCategoryByAdminUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<ICategoryRepository> _categoryRepositoryMock;

    private static readonly User _admin = new()
    {
        Id = 1,
        Username = "admin",
        Email = "admin@mda.fr",
        FirstName = "Admin",
        LastName = "MDA",
        Status = UserStatus.ACTIVE
    };

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.CategoryRepository()).Returns(_categoryRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _categoryRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>()))
            .ReturnsAsync([]);
        _categoryRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => c);
    }

    private CreateCategoryByAdminUseCase CreateUseCase() => new(_repositoryFactoryMock.Object);

    [Test]
    public async Task ExecuteAsync_ValidInput_ReturnsCreatedCategory()
    {
        var result = await CreateUseCase().ExecuteAsync(_admin.Id, "Outils");

        Assert.That(result.Label, Is.EqualTo("Outils"));
    }

    [Test]
    public async Task ExecuteAsync_ValidInput_CallsSaveChanges()
    {
        await CreateUseCase().ExecuteAsync(_admin.Id, "Outils");

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_AdminNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(99)).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(99, "Outils"));
    }

    [Test]
    public void ExecuteAsync_InvalidAdminId_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(0, "Outils"));
    }

    [Test]
    public void ExecuteAsync_EmptyLabel_ThrowsInvalidCategoryLabelException()
    {
        Assert.ThrowsAsync<InvalidCategoryLabelException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, ""));
    }

    [Test]
    public void ExecuteAsync_WhitespaceLabel_ThrowsInvalidCategoryLabelException()
    {
        Assert.ThrowsAsync<InvalidCategoryLabelException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, "   "));
    }

    [Test]
    public void ExecuteAsync_DuplicateLabel_ThrowsDuplicateCategoryLabelException()
    {
        _categoryRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>()))
            .ReturnsAsync([new Category { Id = 2, Label = "Outils" }]);

        Assert.ThrowsAsync<DuplicateCategoryLabelException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, "Outils"));
    }
}
