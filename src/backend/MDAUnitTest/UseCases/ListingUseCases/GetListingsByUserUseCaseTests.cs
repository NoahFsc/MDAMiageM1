using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.UseCases.ListingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.ListingUseCases;

[TestFixture]
public class GetListingsByUserUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private List<Listing> _testListings;

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _listingRepositoryMock = new Mock<IListingRepository>();

        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);

        var testUser = new User
        {
            Id = 1,
            Username = "owner",
            Email = "owner@test.com",
            FirstName = "Owner",
            LastName = "Test"
        };

        var testCategory = new Category { Id = 1, Label = "Outils" };

        _testListings =
        [
            new Listing
            {
                Id = 1,
                Title = "Perceuse",
                Details = "Perceuse en bon état",
                Owner = testUser,
                OwnerId = 1,
                Category = testCategory,
                CategoryId = 1,
                Type = ListingType.CLASSIC,
                Status = ListingStatus.ACTIVE,
                CreatedAt = DateTime.UtcNow,
                Depots = [DepotType.HOME],
                Timeslots = [TimeslotType.AFTERNOON]
            },

            new Listing
            {
                Id = 2,
                Title = "Tondeuse",
                Details = "Tondeuse électrique",
                Owner = testUser,
                OwnerId = 1,
                Category = testCategory,
                CategoryId = 1,
                Type = ListingType.CLASSIC,
                Status = ListingStatus.ACTIVE,
                CreatedAt = DateTime.UtcNow,
                Depots = [DepotType.HOME, DepotType.PUBLIC_PLACE],
                Timeslots = [TimeslotType.WEEKEND]
            }
        ];
    }

    [Test]
    public async Task ExecuteAsync_UserWithListings_ReturnsListings()
    {
        const long userId = 1L;

        _listingRepositoryMock.Setup(r => r.GetActiveByUserIdAsync(userId))
            .ReturnsAsync(_testListings);

        var uc = new GetListingsByUserUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.All(l => l.OwnerId == userId), Is.True);
    }

    [Test]
    public async Task ExecuteAsync_UserWithoutListings_ReturnsEmptyList()
    {
        const long userId = 2L;

        _listingRepositoryMock.Setup(r => r.GetActiveByUserIdAsync(userId))
            .ReturnsAsync(new List<Listing>());

        var uc = new GetListingsByUserUseCase(_repositoryFactoryMock.Object);

        var result = await uc.ExecuteAsync(userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));
    }
}

