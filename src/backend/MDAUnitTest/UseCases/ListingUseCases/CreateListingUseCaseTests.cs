using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.ListingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.ListingUseCases;

[TestFixture]
public class CreateListingUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<ICategoryRepository> _categoryRepositoryMock;
    private User _testOwner;
    private Category _testCategory;

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _listingRepositoryMock = new Mock<IListingRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();

        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.CategoryRepository()).Returns(_categoryRepositoryMock.Object);

        _testOwner = new User
        {
            Id = 1,
            Username = "testuser",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };

        _testCategory = new Category
        {
            Id = 1,
            Label = "Outils"
        };
    }

    [Test]
    public async Task ExecuteAsync_ValidListing_ReturnsCreatedListing()
    {
        const string title = "Perceuse sans fil";
        const string details = "Perceuse en bon état";
        const long ownerId = 1L;
        const long categoryId = 1L;
        const ListingType type = ListingType.CLASSIC;

        _userRepositoryMock.Setup(r => r.FindAsync(ownerId)).ReturnsAsync(_testOwner);
        _categoryRepositoryMock.Setup(r => r.FindAsync(categoryId)).ReturnsAsync(_testCategory);
        _listingRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Listing>()))
            .ReturnsAsync((Listing l) => new Listing
            {
                Id = 1,
                Title = l.Title,
                Details = l.Details,
                Owner = l.Owner,
                OwnerId = l.OwnerId,
                Category = l.Category,
                CategoryId = l.CategoryId,
                Type = l.Type,
                Status = l.Status,
                CreatedAt = l.CreatedAt,
                Depots = l.Depots,
                Timeslots = l.Timeslots
            });

        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        var result = await uc.ExecuteAsync(title, details, ownerId, categoryId, type, depots, timeslots);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Title, Is.EqualTo(title));
            Assert.That(result.Details, Is.EqualTo(details));
            Assert.That(result.OwnerId, Is.EqualTo(ownerId));
            Assert.That(result.CategoryId, Is.EqualTo(categoryId));
            Assert.That(result.Type, Is.EqualTo(type));
            Assert.That(result.Status, Is.EqualTo(ListingStatus.PENDING));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidListing_CallsSaveChanges()
    {
        const string title = "Tondeuse";
        const string details = "Tondeuse électrique";
        const long ownerId = 1L;
        const long categoryId = 1L;
        const ListingType type = ListingType.CLASSIC;

        _userRepositoryMock.Setup(r => r.FindAsync(ownerId)).ReturnsAsync(_testOwner);
        _categoryRepositoryMock.Setup(r => r.FindAsync(categoryId)).ReturnsAsync(_testCategory);
        _listingRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Listing>()))
            .ReturnsAsync((Listing l) => l);

        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        await uc.ExecuteAsync(title, details, ownerId, categoryId, type, depots, timeslots);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ValidListing_CallsCreateAsync()
    {
        const string title = "Service de jardinage";
        const string details = "Je propose mes services";
        const long ownerId = 1L;
        const long categoryId = 1L;
        const ListingType type = ListingType.CLASSIC;

        _userRepositoryMock.Setup(r => r.FindAsync(ownerId)).ReturnsAsync(_testOwner);
        _categoryRepositoryMock.Setup(r => r.FindAsync(categoryId)).ReturnsAsync(_testCategory);
        _listingRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Listing>()))
            .ReturnsAsync((Listing l) => l);

        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        await uc.ExecuteAsync(title, details, ownerId, categoryId, type, depots, timeslots);

        _listingRepositoryMock.Verify(
            r => r.CreateAsync(It.Is<Listing>(l =>
                l.Title == title &&
                l.Details == details &&
                l.OwnerId == ownerId &&
                l.CategoryId == categoryId &&
                l.Type == type)),
            Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_WithCustomStatus_UsesProvidedStatus()
    {
        const string title = "Annonce bloquée";
        const string details = "Test";
        const long ownerId = 1L;
        const long categoryId = 1L;
        const ListingType type = ListingType.CLASSIC;
        const ListingStatus status = ListingStatus.BLOCKED;

        _userRepositoryMock.Setup(r => r.FindAsync(ownerId)).ReturnsAsync(_testOwner);
        _categoryRepositoryMock.Setup(r => r.FindAsync(categoryId)).ReturnsAsync(_testCategory);
        _listingRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Listing>()))
            .ReturnsAsync((Listing l) => l);

        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        var result = await uc.ExecuteAsync(title, details, ownerId, categoryId, type, depots, timeslots, null, status);

        Assert.That(result.Status, Is.EqualTo(ListingStatus.BLOCKED));
    }

    [Test]
    public async Task ExecuteAsync_SearchTypeListing_CreatesSearchListing()
    {
        const string title = "Recherche perceuse";
        const string details = "Je cherche une perceuse";
        const long ownerId = 1L;
        const long categoryId = 1L;
        const ListingType type = ListingType.SEARCH;

        _userRepositoryMock.Setup(r => r.FindAsync(ownerId)).ReturnsAsync(_testOwner);
        _categoryRepositoryMock.Setup(r => r.FindAsync(categoryId)).ReturnsAsync(_testCategory);
        _listingRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Listing>()))
            .ReturnsAsync((Listing l) => l);

        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        var result = await uc.ExecuteAsync(title, details, ownerId, categoryId, type, depots, timeslots);

        Assert.That(result.Type, Is.EqualTo(ListingType.SEARCH));
    }

    [Test]
    public void ExecuteAsync_NullTitle_ThrowsInvalidListingTitleException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingTitleException>(() =>
            uc.ExecuteAsync(null!, "details", 1L, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_EmptyTitle_ThrowsInvalidListingTitleException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingTitleException>(() =>
            uc.ExecuteAsync("", "details", 1L, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_WhitespaceTitle_ThrowsInvalidListingTitleException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingTitleException>(() =>
            uc.ExecuteAsync("   ", "details", 1L, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_NullDetails_ThrowsInvalidListingDetailsException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingDetailsException>(() =>
            uc.ExecuteAsync("title", null!, 1L, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_EmptyDetails_ThrowsInvalidListingDetailsException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingDetailsException>(() =>
            uc.ExecuteAsync("title", "", 1L, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_WhitespaceDetails_ThrowsInvalidListingDetailsException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingDetailsException>(() =>
            uc.ExecuteAsync("title", "   ", 1L, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_ZeroOwnerId_ThrowsInvalidListingOwnerException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingOwnerException>(() =>
            uc.ExecuteAsync("title", "details", 0L, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_NegativeOwnerId_ThrowsInvalidListingOwnerException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingOwnerException>(() =>
            uc.ExecuteAsync("title", "details", -1L, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_ZeroCategoryId_ThrowsInvalidListingCategoryException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingCategoryException>(() =>
            uc.ExecuteAsync("title", "details", 1L, 0L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_NegativeCategoryId_ThrowsInvalidListingCategoryException()
    {
        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<InvalidListingCategoryException>(() =>
            uc.ExecuteAsync("title", "details", 1L, -1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_NonExistentOwner_ThrowsUserNotFoundException()
    {
        var ownerId = 999L;
        _userRepositoryMock.Setup(r => r.FindAsync(ownerId)).ReturnsAsync((User?)null);

        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<UserNotFoundException>(() =>
            uc.ExecuteAsync("title", "details", ownerId, 1L, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public void ExecuteAsync_NonExistentCategory_ThrowsCategoryNotFoundException()
    {
        var categoryId = 999L;
        _userRepositoryMock.Setup(r => r.FindAsync(1L)).ReturnsAsync(_testOwner);
        _categoryRepositoryMock.Setup(r => r.FindAsync(categoryId)).ReturnsAsync((Category?)null);

        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        Assert.ThrowsAsync<CategoryNotFoundException>(() =>
            uc.ExecuteAsync("title", "details", 1L, categoryId, ListingType.CLASSIC, depots, timeslots));
    }

    [Test]
    public async Task ExecuteAsync_ValidListing_SetsCreatedAtToUtcNow()
    {
        var beforeExecution = DateTime.UtcNow;

        const string title = "Test";
        const string details = "Test";
        const long ownerId = 1L;
        const long categoryId = 1L;
        const ListingType type = ListingType.CLASSIC;

        _userRepositoryMock.Setup(r => r.FindAsync(ownerId)).ReturnsAsync(_testOwner);
        _categoryRepositoryMock.Setup(r => r.FindAsync(categoryId)).ReturnsAsync(_testCategory);
        _listingRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Listing>()))
            .ReturnsAsync((Listing l) => l);

        var uc = new CreateListingUseCase(_repositoryFactoryMock.Object);
        var depots = new List<DepotType> { DepotType.HOME };
        var timeslots = new List<TimeslotType> { TimeslotType.MORNING };

        var result = await uc.ExecuteAsync(title, details, ownerId, categoryId, type, depots, timeslots);

        var afterExecution = DateTime.UtcNow;

        Assert.That(result.CreatedAt, Is.InRange(beforeExecution, afterExecution));
    }
}


