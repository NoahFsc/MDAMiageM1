using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.CategoryExceptions;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Services;
using MDADomain.UseCases.ListingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.ListingUseCases;

[TestFixture]
public class UpdateListingUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private Mock<ICategoryRepository> _categoryRepositoryMock;
    private Mock<IPhotoRepository> _photoRepositoryMock;
    private Mock<IImageService> _imageServiceMock;
    private Listing _testListing;
    private Category _testCategory;

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _listingRepositoryMock = new Mock<IListingRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
        _photoRepositoryMock = new Mock<IPhotoRepository>();
        _imageServiceMock = new Mock<IImageService>();

        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.CategoryRepository()).Returns(_categoryRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.PhotoRepository()).Returns(_photoRepositoryMock.Object);

        _testCategory = new Category
        {
            Id = 1,
            Label = "Outils"
        };

        _testListing = new Listing
        {
            Id = 1,
            Title = "Perceuse",
            Details = "Perceuse en bon état",
            Owner = new User { Id = 1, Username = "owner", Email = "owner@test.com", FirstName = "Owner", LastName = "Test" },
            OwnerId = 1,
            Category = _testCategory,
            CategoryId = 1,
            Type = ListingType.CLASSIC,
            Status = ListingStatus.ACTIVE,
            CreatedAt = DateTime.UtcNow,
            Depots = [DepotType.HOME],
            Timeslots = [TimeslotType.AFTERNOON]
        };
    }

    [Test]
    public async Task ExecuteAsync_ValidUpdate_ReturnsUpdatedListing()
    {
        const string newTitle = "Perceuse modifiée";
        const long userId = 1L;

        _listingRepositoryMock.Setup(r => r.FindAsNoTrackingAsync(_testListing.Id))
            .ReturnsAsync(_testListing);
        _listingRepositoryMock.Setup(r => r.FindAsync(_testListing.Id))
            .ReturnsAsync(_testListing);
        _listingRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Listing>()));

        var uc = new UpdateListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        var result = await uc.ExecuteAsync(_testListing.Id, userId, title: newTitle);

        Assert.That(result, Is.Not.Null);
        _listingRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Listing>()), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_ListingNotFound_ThrowsListingNotFoundException()
    {
        _listingRepositoryMock.Setup(r => r.FindAsync(999L)).ReturnsAsync((Listing?)null);

        var uc = new UpdateListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        Assert.ThrowsAsync<ListingNotFoundException>(
            async () => await uc.ExecuteAsync(999L, 1L, title: "New Title")
        );
    }

    [Test]
    public void ExecuteAsync_UnauthorizedUser_ThrowsUnauthorizedListingAccessException()
    {
        const long unauthorizedUserId = 2L;

        _listingRepositoryMock.Setup(r => r.FindAsNoTrackingAsync(_testListing.Id))
            .ReturnsAsync(_testListing);

        var uc = new UpdateListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        Assert.ThrowsAsync<UnauthorizedListingAccessException>(
            async () => await uc.ExecuteAsync(_testListing.Id, unauthorizedUserId, title: "New Title")
        );
    }

    [Test]
    public void ExecuteAsync_EmptyTitle_ThrowsInvalidListingTitleException()
    {
        _listingRepositoryMock.Setup(r => r.FindAsNoTrackingAsync(_testListing.Id))
            .ReturnsAsync(_testListing);

        var uc = new UpdateListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        Assert.ThrowsAsync<InvalidListingTitleException>(
            async () => await uc.ExecuteAsync(_testListing.Id, 1L, title: "")
        );
    }

    [Test]
    public void ExecuteAsync_EmptyDetails_ThrowsInvalidListingDetailsException()
    {
        _listingRepositoryMock.Setup(r => r.FindAsNoTrackingAsync(_testListing.Id))
            .ReturnsAsync(_testListing);

        var uc = new UpdateListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        Assert.ThrowsAsync<InvalidListingDetailsException>(
            async () => await uc.ExecuteAsync(_testListing.Id, 1L, details: "")
        );
    }

    [Test]
    public void ExecuteAsync_InvalidCategoryId_ThrowsCategoryNotFoundException()
    {
        _listingRepositoryMock.Setup(r => r.FindAsNoTrackingAsync(_testListing.Id))
            .ReturnsAsync(_testListing);
        _categoryRepositoryMock.Setup(r => r.FindAsync(999L)).ReturnsAsync((Category?)null);

        var uc = new UpdateListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        Assert.ThrowsAsync<CategoryNotFoundException>(
            async () => await uc.ExecuteAsync(_testListing.Id, 1L, categoryId: 999L)
        );
    }
}

