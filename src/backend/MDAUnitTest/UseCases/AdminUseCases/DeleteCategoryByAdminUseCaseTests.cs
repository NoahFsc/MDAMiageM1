using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.AdminUseCases;
using Moq;

namespace MDAUnitTest.UseCases.AdminUseCases;

[TestFixture]
public class DeleteCategoryByAdminUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<ICategoryRepository> _categoryRepositoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;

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
        _listingRepositoryMock = new Mock<IListingRepository>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.CategoryRepository()).Returns(_categoryRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.FindAsync(_admin.Id)).ReturnsAsync(_admin);
        _categoryRepositoryMock.Setup(r => r.FindAsync(_category.Id)).ReturnsAsync(_category);
        _categoryRepositoryMock.Setup(r => r.DeleteAsync(_category.Id)).Returns(Task.CompletedTask);
        _listingRepositoryMock
            .Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Listing, bool>>>()))
            .ReturnsAsync(0);
    }

    private DeleteCategoryByAdminUseCase CreateUseCase() => new(_repositoryFactoryMock.Object);

    [Test]
    public async Task ExecuteAsync_ValidInput_DeletesCategory()
    {
        await CreateUseCase().ExecuteAsync(_admin.Id, _category.Id);

        _categoryRepositoryMock.Verify(r => r.DeleteAsync(_category.Id), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ValidInput_CallsSaveChanges()
    {
        await CreateUseCase().ExecuteAsync(_admin.Id, _category.Id);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_AdminNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(99)).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(99, _category.Id));
    }

    [Test]
    public void ExecuteAsync_InvalidAdminId_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(0, _category.Id));
    }

    [Test]
    public void ExecuteAsync_CategoryNotFound_ThrowsCategoryNotFoundException()
    {
        _categoryRepositoryMock.Setup(r => r.FindAsync(99L)).ReturnsAsync((Category?)null);

        Assert.ThrowsAsync<CategoryNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, 99));
    }

    [Test]
    public void ExecuteAsync_InvalidCategoryId_ThrowsCategoryNotFoundException()
    {
        _categoryRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((Category?)null);

        Assert.ThrowsAsync<CategoryNotFoundException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, 0));
    }

    [Test]
    public void ExecuteAsync_CategoryHasListings_ThrowsCategoryHasListingsException()
    {
        _listingRepositoryMock
            .Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Listing, bool>>>()))
            .ReturnsAsync(3);

        Assert.ThrowsAsync<CategoryHasListingsException>(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, _category.Id));
    }

    [Test]
    public async Task ExecuteAsync_CategoryHasNoListings_DoesNotThrow()
    {
        _listingRepositoryMock
            .Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Listing, bool>>>()))
            .ReturnsAsync(0);

        Assert.DoesNotThrowAsync(() =>
            CreateUseCase().ExecuteAsync(_admin.Id, _category.Id));

        await Task.CompletedTask;
    }
}
