using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.UseCases.CategoryUseCases;
using Moq;

namespace MDAUnitTest.UseCases.CategoryUseCases;

[TestFixture]
public class CreateCategoryUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<ICategoryRepository> _categoryRepositoryMock;

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
        _repositoryFactoryMock.Setup(f => f.CategoryRepository()).Returns(_categoryRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidLabel_ReturnsCreatedCategory()
    {
        var label = "Électronique";
        _categoryRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>()))
            .ReturnsAsync(new List<Category>());
        _categoryRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => new Category { Id = 1, Label = c.Label });

        var uc = new CreateCategoryUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(label);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Label, Is.EqualTo(label));
            Assert.That(result.Id, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidLabel_CallsSaveChanges()
    {
        var label = "Sport";
        _categoryRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>()))
            .ReturnsAsync(new List<Category>());
        _categoryRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => new Category { Id = 1, Label = c.Label });

        var uc = new CreateCategoryUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(label);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ValidLabel_CallsCreateAsync()
    {
        var label = "Jardinage";
        _categoryRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>()))
            .ReturnsAsync(new List<Category>());
        _categoryRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => new Category { Id = 1, Label = c.Label });

        var uc = new CreateCategoryUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(label);

        _categoryRepositoryMock.Verify(r => r.CreateAsync(It.Is<Category>(c => c.Label == label)), Times.Once);
    }

    [Test]
    public void ExecuteAsync_NullLabel_ThrowsInvalidCategoryLabelException()
    {
        var uc = new CreateCategoryUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidCategoryLabelException>(() => uc.ExecuteAsync(null!));
    }

    [Test]
    public void ExecuteAsync_EmptyLabel_ThrowsInvalidCategoryLabelException()
    {
        var uc = new CreateCategoryUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidCategoryLabelException>(() => uc.ExecuteAsync(""));
    }

    [Test]
    public void ExecuteAsync_WhitespaceLabel_ThrowsInvalidCategoryLabelException()
    {
        var uc = new CreateCategoryUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidCategoryLabelException>(() => uc.ExecuteAsync("   "));
    }

    [Test]
    public void ExecuteAsync_DuplicateLabel_ThrowsDuplicateCategoryLabelException()
    {
        var label = "Outils";
        var existingCategory = new Category { Id = 1, Label = label };
        _categoryRepositoryMock.Setup(r => r.FindByConditionAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>>()))
            .ReturnsAsync(new List<Category> { existingCategory });

        var uc = new CreateCategoryUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<DuplicateCategoryLabelException>(() => uc.ExecuteAsync(label));
    }
}




