using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Exceptions.PhotoExceptions;
using MDADomain.UseCases.PhotoUseCases;
using Moq;

namespace MDAUnitTest.UseCases.PhotoUseCases;

[TestFixture]
public class CreatePhotoUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IPhotoRepository> _photoRepositoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _photoRepositoryMock = new Mock<IPhotoRepository>();
        _listingRepositoryMock = new Mock<IListingRepository>();
        _repositoryFactoryMock.Setup(f => f.PhotoRepository()).Returns(_photoRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidPhotoWithoutListing_ReturnsCreatedPhoto()
    {
        var url = "http://example.com/photo.jpg";
        var index = 1;
        _photoRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Photo>()))
            .ReturnsAsync((Photo p) => new Photo { Id = 1, Url = p.Url, Index = p.Index, ListingId = p.ListingId });

        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(url, index);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Url, Is.EqualTo(url));
            Assert.That(result.Index, Is.EqualTo(index));
            Assert.That(result.ListingId, Is.Null);
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidPhotoWithListing_ReturnsCreatedPhoto()
    {
        var url = "http://example.com/photo.jpg";
        var index = 2;
        long listingId = 5;
        var owner = new User
        {
            Id = 1,
            Username = "testuser",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        var category = new Category
        {
            Id = 1,
            Label = "Test Category"
        };
        var listing = new Listing
        {
            Id = listingId,
            Title = "Test Listing",
            Details = "Test Details",
            Type = ListingType.CLASSIC,
            Owner = owner,
            OwnerId = owner.Id,
            Category = category,
            CategoryId = category.Id,
            Depots = [DepotType.HOME],
            Timeslots = [TimeslotType.AFTERNOON]
        };

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId)).ReturnsAsync(listing);
        _photoRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Photo>()))
            .ReturnsAsync((Photo p) => new Photo { Id = 1, Url = p.Url, Index = p.Index, ListingId = p.ListingId });

        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(url, index, listingId);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Url, Is.EqualTo(url));
            Assert.That(result.Index, Is.EqualTo(index));
            Assert.That(result.ListingId, Is.EqualTo(listingId));
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidPhoto_CallsSaveChanges()
    {
        var url = "http://example.com/photo.jpg";
        var index = 1;
        _photoRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Photo>()))
            .ReturnsAsync((Photo p) => new Photo { Id = 1, Url = p.Url, Index = p.Index, ListingId = p.ListingId });

        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(url, index);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ValidPhoto_CallsCreateAsync()
    {
        var url = "http://example.com/photo.jpg";
        var index = 3;
        _photoRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Photo>()))
            .ReturnsAsync((Photo p) => new Photo { Id = 1, Url = p.Url, Index = p.Index, ListingId = p.ListingId });

        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        await uc.ExecuteAsync(url, index);

        _photoRepositoryMock.Verify(r => r.CreateAsync(It.Is<Photo>(p => p.Url == url && p.Index == index)),
            Times.Once);
    }

    [Test]
    public void ExecuteAsync_NullUrl_ThrowsInvalidPhotoUrlException()
    {
        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidPhotoUrlException>(() => uc.ExecuteAsync(null!, 1));
    }

    [Test]
    public void ExecuteAsync_EmptyUrl_ThrowsInvalidPhotoUrlException()
    {
        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidPhotoUrlException>(() => uc.ExecuteAsync("", 1));
    }

    [Test]
    public void ExecuteAsync_WhitespaceUrl_ThrowsInvalidPhotoUrlException()
    {
        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidPhotoUrlException>(() => uc.ExecuteAsync("   ", 1));
    }

    [Test]
    public void ExecuteAsync_NegativeIndex_ThrowsInvalidPhotoIndexException()
    {
        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<InvalidPhotoIndexException>(() => uc.ExecuteAsync("http://example.com/photo.jpg", -1));
    }

    [Test]
    public void ExecuteAsync_NonExistentListing_ThrowsListingNotFoundException()
    {
        var url = "http://example.com/photo.jpg";
        var index = 1;
        long listingId = 999;

        _listingRepositoryMock.Setup(r => r.FindAsync(listingId)).ReturnsAsync((Listing?)null);

        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ListingNotFoundException>(() => uc.ExecuteAsync(url, index, listingId));
    }

    [Test]
    public async Task ExecuteAsync_ZeroIndex_IsValid()
    {
        var url = "http://example.com/photo.jpg";
        var index = 0;
        _photoRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Photo>()))
            .ReturnsAsync((Photo p) => new Photo { Id = 1, Url = p.Url, Index = p.Index, ListingId = p.ListingId });

        var uc = new CreatePhotoUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(url, index);

        Assert.That(result.Index, Is.EqualTo(0));
    }
}



