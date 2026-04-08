using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.UseCases.AdminUseCases;
using Moq;

namespace MDAUnitTest.UseCases.AdminUseCases;

[TestFixture]
public class GetAllListingsUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;

    private static readonly User _owner = new()
    {
        Id        = 1,
        Username  = "owner",
        Email     = "owner@mda.fr",
        FirstName = "Jean",
        LastName  = "Dupont",
        Status    = UserStatus.ACTIVE,
    };

    [SetUp]
    public void SetUp()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _listingRepositoryMock = new Mock<IListingRepository>();

        _repositoryFactoryMock
            .Setup(f => f.ListingRepository())
            .Returns(_listingRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ReturnsAllListings_WhenRepositoryHasData()
    {
        var listings = new List<Listing> { CreateListing(1), CreateListing(2) };
        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync(listings);

        var uc = new GetAllListingsUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync();

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ExecuteAsync_MapsListingToDto_Correctly()
    {
        var listing = CreateListing(1);
        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync([listing]);

        var uc = new GetAllListingsUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync();

        var item = result[0];
        Assert.Multiple(() =>
        {
            Assert.That(item.Id,                 Is.EqualTo(1));
            Assert.That(item.Title,              Is.EqualTo("Annonce 1"));
            Assert.That(item.Details,            Is.EqualTo("Détails de l'annonce 1"));
            Assert.That(item.Status,             Is.EqualTo("ACTIVE"));
            Assert.That(item.Type,               Is.EqualTo("CLASSIC"));
            Assert.That(item.Owner.Id,           Is.EqualTo(_owner.Id));
            Assert.That(item.Owner.FirstName,    Is.EqualTo(_owner.FirstName));
            Assert.That(item.Owner.LastName,     Is.EqualTo(_owner.LastName));
            Assert.That(item.Category.Id,        Is.EqualTo(1));
            Assert.That(item.Category.Label,     Is.EqualTo("Outils"));
        });
    }

    [Test]
    public async Task ExecuteAsync_ReturnsEmptyList_WhenNoListings()
    {
        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync([]);

        var uc = new GetAllListingsUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task ExecuteAsync_CallsRepositoryExactlyOnce()
    {
        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync([]);

        var uc = new GetAllListingsUseCase(_repositoryFactoryMock.Object);
        await uc.ExecuteAsync();

        _listingRepositoryMock.Verify(r => r.FindAllAsync(), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_DistanceKm_IsNull()
    {
        var listings = new List<Listing> { CreateListing(1), CreateListing(2) };
        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync(listings);

        var uc = new GetAllListingsUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync();

        Assert.That(result, Has.All.Matches<MDADomain.Dtos.ListingResponseDto>(dto => dto.DistanceKm == null));
    }

    [Test]
    public async Task ExecuteAsync_MultipleListings_AllMapped()
    {
        var listings = Enumerable.Range(1, 5).Select(i => CreateListing(i)).ToList();
        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync(listings);

        var uc = new GetAllListingsUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync();

        Assert.That(result, Has.Count.EqualTo(5));
    }

    [Test]
    public async Task ExecuteAsync_PendingListings_AppearBeforeActive()
    {
        var pendingListing = new Listing
        {
            Id         = 10,
            Title      = "Annonce en attente",
            Details    = "Détails",
            Owner      = _owner,
            OwnerId    = _owner.Id,
            Category   = new Category { Id = 1, Label = "Outils" },
            CategoryId = 1,
            CreatedAt  = DateTime.UtcNow.AddDays(-5),
            Status     = ListingStatus.PENDING,
            Type       = ListingType.CLASSIC,
            Depots     = [DepotType.HOME],
            Timeslots  = [TimeslotType.WEEKEND],
        };

        var activeListing = CreateListing(1);

        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync([activeListing, pendingListing]);

        var uc = new GetAllListingsUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync();

        Assert.That(result[0].Status, Is.EqualTo("PENDING"));
    }

    [Test]
    public async Task ExecuteAsync_SameStatus_OrderedByCreatedAtDescending()
    {
        var older = CreateListing(1);
        var newer = new Listing
        {
            Id         = 2,
            Title      = "Annonce 2",
            Details    = "Détails 2",
            Owner      = _owner,
            OwnerId    = _owner.Id,
            Category   = new Category { Id = 1, Label = "Outils" },
            CategoryId = 1,
            CreatedAt  = DateTime.UtcNow,
            Status     = ListingStatus.ACTIVE,
            Type       = ListingType.CLASSIC,
            Depots     = [DepotType.HOME],
            Timeslots  = [TimeslotType.WEEKEND],
        };

        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync([older, newer]);

        var uc = new GetAllListingsUseCase(_repositoryFactoryMock.Object);
        var result = await uc.ExecuteAsync();

        Assert.That(result[0].Id, Is.EqualTo(2));
    }

    private static Listing CreateListing(long id) => new()
    {
        Id         = id,
        Title      = $"Annonce {id}",
        Details    = $"Détails de l'annonce {id}",
        Owner      = _owner,
        OwnerId    = _owner.Id,
        Category   = new Category { Id = 1, Label = "Outils" },
        CategoryId = 1,
        CreatedAt  = DateTime.UtcNow.AddDays(-id),
        Status     = ListingStatus.ACTIVE,
        Type       = ListingType.CLASSIC,
        Depots     = [DepotType.HOME],
        Timeslots  = [TimeslotType.WEEKEND],
    };
}
