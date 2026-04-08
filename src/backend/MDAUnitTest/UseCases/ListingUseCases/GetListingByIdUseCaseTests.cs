using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.UseCases.ListingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.ListingUseCases;

[TestFixture]
public class GetListingByIdUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private Listing _testListing;

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _listingRepositoryMock = new Mock<IListingRepository>();

        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);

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
            Depots = [DepotType.HOME],
            Timeslots = [TimeslotType.AFTERNOON]
        };
    }

    [Test]
    public async Task ExecuteAsync_ExistingListing_ReturnsListing()
    {
        _listingRepositoryMock.Setup(r => r.FindAsync(_testListing.Id))
            .ReturnsAsync(_testListing);

        var uc = new GetListingByIdUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(_testListing.Id);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Id, Is.EqualTo(_testListing.Id));
            Assert.That(result.Title, Is.EqualTo(_testListing.Title));
            Assert.That(result.Details, Is.EqualTo(_testListing.Details));
        });
    }

    [Test]
    public void ExecuteAsync_NonExistingListing_ThrowsListingNotFoundException()
    {
        _listingRepositoryMock.Setup(r => r.FindAsync(999L)).ReturnsAsync((Listing?)null);

        var uc = new GetListingByIdUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<ListingNotFoundException>(
            async () => await uc.ExecuteAsync(999L)
        );
    }
}

