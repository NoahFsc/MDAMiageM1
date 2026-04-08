using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.AdminUseCases;
using Moq;

namespace MDAUnitTest.UseCases.AdminUseCases;

[TestFixture]
public class UpdateCategoryByAdminUseCaseTests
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

    private static readonly Category _category = new() { Id = 1, Label = "Outils" };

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
        _categoryRepositoryMock.Setup(r => r.FindAsync(_category.Id)).ReturnsAsync(_category);
        _categoryRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>()))
            .ReturnsAsync([]);
        _categoryRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Category>())).Returns(Task.CompletedTask);
    }

    private UpdateCategoryByAdminUseCase CreateUseCase() => new(_repositoryFactoryMock.Object);

    [Test]
    public async Task ExecuteAsync_ValidInput_UpdatesLabel()
    {
        var result = await CreateUseCase().ExecuteAsync(_admin.Id, _category.Id, "Jardinage");

        Assert.That(result.Label, Is.EqualTo("Jardinage"));
    }

    [Test]
    public async Task ExecuteAsync_ValidInput_CallsSaveChanges()
    {
        await CreateUseCase().ExecuteAsync(_admin.Id, _category.Id, "Jardinage");

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_AdminNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(99)).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(99, _category.Id, "Jardinage"));
    }

    [Test]
    public void ExecuteAsync_InvalidAdminId_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(0, _category.Id, "Jardinage"));
    }

    [Test]
    public void ExecuteAsync_CategoryNotFound_ThrowsCategoryNotFoundException()
    {
        _categoryRepositoryMock.Setup(r => r.FindAsync(99L)).ReturnsAsync((Category?)null);

        Assert.ThrowsAsync<CategoryNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, 99, "Jardinage"));
    }

    [Test]
    public void ExecuteAsync_EmptyLabel_ThrowsInvalidCategoryLabelException()
    {
        Assert.ThrowsAsync<InvalidCategoryLabelException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, _category.Id, ""));
    }

    [Test]
    public void ExecuteAsync_WhitespaceLabel_ThrowsInvalidCategoryLabelException()
    {
        Assert.ThrowsAsync<InvalidCategoryLabelException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, _category.Id, "   "));
    }

    [Test]
    public void ExecuteAsync_DuplicateLabel_ThrowsDuplicateCategoryLabelException()
    {
        _categoryRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>()))
            .ReturnsAsync([new Category { Id = 2, Label = "Jardinage" }]);

        Assert.ThrowsAsync<DuplicateCategoryLabelException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, _category.Id, "Jardinage"));
    }
}
