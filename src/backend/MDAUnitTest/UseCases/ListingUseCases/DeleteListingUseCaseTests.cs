using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Services;
using MDADomain.UseCases.ListingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.ListingUseCases;

[TestFixture]
public class DeleteListingUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private Mock<IPhotoRepository> _photoRepositoryMock;
    private Mock<IImageService> _imageServiceMock;
    private Listing _testListing;

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _listingRepositoryMock = new Mock<IListingRepository>();
        _photoRepositoryMock = new Mock<IPhotoRepository>();
        _imageServiceMock = new Mock<IImageService>();

        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.PhotoRepository()).Returns(_photoRepositoryMock.Object);

        _testListing = new Listing
        {
            Id = 1,
            Title = "Perceuse",
            Details = "Perceuse en bon état",
            Owner = new User { Id = 1, Username = "owner", Email = "owner@test.com", FirstName = "Owner", LastName = "Test" },
            OwnerId = 1,
            Category = new Category { Id = 1, Label = "Outils" },
            CategoryId = 1,
            Type = ListingType.CLASSIC,
            Status = ListingStatus.ACTIVE,
            CreatedAt = DateTime.UtcNow,
            Depots = new List<DepotType> { DepotType.HOME },
            Timeslots = new List<TimeslotType> { TimeslotType.MORNING },
            Photos = new List<Photo>
            {
                new() { Id = 1, Url = "/uploads/test1.jpg", Index = 0, ListingId = 1 },
                new() { Id = 2, Url = "/uploads/test2.jpg", Index = 1, ListingId = 1 }
            }
        };
    }

    [Test]
    public async Task ExecuteAsync_ValidDelete_DeletesListingAndPhotos()
    {
        const long userId = 1L;

        _listingRepositoryMock.Setup(r => r.FindAsync(_testListing.Id))
            .ReturnsAsync(_testListing);
        _imageServiceMock.Setup(s => s.DeleteImageAsync(It.IsAny<string>()))
            .ReturnsAsync(true);

        var uc = new DeleteListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        await uc.ExecuteAsync(_testListing.Id, userId);

        _imageServiceMock.Verify(s => s.DeleteImageAsync(It.IsAny<string>()), Times.Exactly(2));
        _photoRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Photo>()), Times.Exactly(2));
        _listingRepositoryMock.Verify(r => r.DeleteAsync(_testListing), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ListingWithoutPhotos_DeletesOnlyListing()
    {
        const long userId = 1L;
        var listingWithoutPhotos = new Listing
        {
            Id = 2,
            Title = "Tondeuse",
            Details = "Tondeuse sans photos",
            Owner = new User { Id = 1, Username = "owner", Email = "owner@test.com", FirstName = "Owner", LastName = "Test" },
            OwnerId = 1,
            Category = new Category { Id = 1, Label = "Outils" },
            CategoryId = 1,
            Type = ListingType.CLASSIC,
            Status = ListingStatus.ACTIVE,
            CreatedAt = DateTime.UtcNow,
            Depots = new List<DepotType> { DepotType.HOME },
            Timeslots = new List<TimeslotType> { TimeslotType.MORNING },
            Photos = null
        };

        _listingRepositoryMock.Setup(r => r.FindAsync(listingWithoutPhotos.Id))
            .ReturnsAsync(listingWithoutPhotos);

        var uc = new DeleteListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        await uc.ExecuteAsync(listingWithoutPhotos.Id, userId);

        _imageServiceMock.Verify(s => s.DeleteImageAsync(It.IsAny<string>()), Times.Never);
        _photoRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Photo>()), Times.Never);
        _listingRepositoryMock.Verify(r => r.DeleteAsync(listingWithoutPhotos), Times.Once);
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_ListingNotFound_ThrowsListingNotFoundException()
    {
        _listingRepositoryMock.Setup(r => r.FindAsync(999L)).ReturnsAsync((Listing?)null);

        var uc = new DeleteListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        Assert.ThrowsAsync<ListingNotFoundException>(
            async () => await uc.ExecuteAsync(999L, 1L)
        );
    }

    [Test]
    public void ExecuteAsync_UnauthorizedUser_ThrowsUnauthorizedListingAccessException()
    {
        var unauthorizedUserId = 2L;

        _listingRepositoryMock.Setup(r => r.FindAsync(_testListing.Id))
            .ReturnsAsync(_testListing);

        var uc = new DeleteListingUseCase(_repositoryFactoryMock.Object, _imageServiceMock.Object);

        Assert.ThrowsAsync<UnauthorizedListingAccessException>(
            async () => await uc.ExecuteAsync(_testListing.Id, unauthorizedUserId)
        );
    }
}


