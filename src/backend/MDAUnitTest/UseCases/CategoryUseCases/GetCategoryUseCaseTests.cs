using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.UseCases.CategoryUseCases;
using Moq;

namespace MDAUnitTest.UseCases.CategoryUseCases;

public class GetCategoryUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<ICategoryRepository> _categoryRepositoryMock;

    [SetUp]
    public void Setup()
    {        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
        _repositoryFactoryMock.Setup(rf => rf.CategoryRepository()).Returns(_categoryRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ShouldReturnCategories_WhenCategoriesExist()
    {
        var categories = new List<Category>
        {
            new Category { Id = 1, Label = "Category 1" },
            new Category { Id = 2, Label = "Category 2" }
        };
        _categoryRepositoryMock.Setup(cr => cr.FindAllAsync()).ReturnsAsync(categories);
        var useCase = new GetCategoryUseCase(_repositoryFactoryMock.Object);
        var result = await useCase.ExecuteAsync();
        Assert.That(result, Is.EquivalentTo(categories));
    }

    [Test]
    public void ExecuteAsync_ShouldThrowCategoryNotFoundException_WhenNoCategoriesExist()
    {
        _categoryRepositoryMock.Setup(cr => cr.FindAllAsync()).ReturnsAsync(new List<Category>());
        var useCase = new GetCategoryUseCase(_repositoryFactoryMock.Object);
        Assert.ThrowsAsync<CategoryNotFoundException>(async () => await useCase.ExecuteAsync());
    }

}
