using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.ListingExceptions;
using MDADomain.Services;
using MDADomain.UseCases.ListingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.ListingUseCases;

[TestFixture]
public class SearchListingsUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private Mock<IDistanceCalculatorService> _distanceCalculatorServiceMock;

    private static readonly User _connectedUser = new()
    {
        Id        = 99,
        Username  = "connected",
        Email     = "connected@test.com",
        FirstName = "Connected",
        LastName  = "User",
        Status    = UserStatus.PENDING,
        Latitude  = 49.8942,
        Longitude = 2.2957
    };

    private static readonly Category _category1 = new() { Id = 1, Label = "Outillage" };
    private static readonly Category _category2 = new() { Id = 2, Label = "Services" };

    private static readonly User _ownerFar  = new() { Id = 10, Username = "far",  Email = "far@test.com",  FirstName = "A", LastName = "A", Status = UserStatus.PENDING, Latitude = 48.8566, Longitude = 2.3522 };
    private static readonly User _ownerNear = new() { Id = 11, Username = "near", Email = "near@test.com", FirstName = "B", LastName = "B", Status = UserStatus.PENDING, Latitude = 49.9000, Longitude = 2.3000 };
    private static readonly User _ownerMid  = new() { Id = 12, Username = "mid",  Email = "mid@test.com",  FirstName = "C", LastName = "C", Status = UserStatus.PENDING, Latitude = 49.4000, Longitude = 2.0000 };

    private static User CreateOwnerWithCoords() => new()
    {
        Id        = 1,
        Username  = "owner",
        Email     = "owner@test.com",
        FirstName = "Owner",
        LastName  = "User",
        Status    = UserStatus.PENDING,
        Latitude  = 49.8942,
        Longitude = 2.2957
    };

    private List<Listing> CreateAllListings()
    {
        var owner = CreateOwnerWithCoords();
        return
        [
            new Listing { Id = 1, Title = "Loin",       Details = "Perceuse disponible pour emprunt le week-end", Owner = owner, OwnerId = owner.Id, Category = _category1, CategoryId = _category1.Id, Type = ListingType.CLASSIC, CreatedAt = DateTime.UtcNow, Depots = [DepotType.HOME], Timeslots = [TimeslotType.WEEKEND] },
            new Listing { Id = 2, Title = "Milieu", Details = "Je cherche une tondeuse pour le week-end",      Owner = owner, OwnerId = owner.Id, Category = _category2, CategoryId = _category2.Id, Type = ListingType.SEARCH,  CreatedAt = DateTime.UtcNow, Depots = [DepotType.HOME], Timeslots = [TimeslotType.WEEKEND] },
            new Listing { Id = 3, Title = "Proche",      Details = "Disponible pour aider à porter des meubles",   Owner = owner, OwnerId = owner.Id, Category = _category2, CategoryId = _category2.Id, Type = ListingType.CLASSIC, CreatedAt = DateTime.UtcNow, Depots = [DepotType.HOME], Timeslots = [TimeslotType.WEEKEND] }
        ];
    }

    private List<Listing> CreateDistanceListings() =>
    [
        new Listing
        {
            Id = 1,
            Title = "Loin",
            Details = "Perceuse disponible pour emprunt le week-end",
            Owner = _ownerFar,
            OwnerId = _ownerFar.Id,
            Category = _category1,
            CategoryId = _category1.Id,
            Type = ListingType.CLASSIC,
            CreatedAt = DateTime.UtcNow,
            Depots = [DepotType.HOME],
            Timeslots = [TimeslotType.WEEKEND]
        },
        new Listing
        {
            Id = 2,
            Title = "Milieu",
            Details = "Je cherche une tondeuse pour le week-end",
            Owner = _ownerMid,
            OwnerId = _ownerMid.Id,
            Category = _category2,
            CategoryId = _category2.Id,
            Type = ListingType.SEARCH,
            CreatedAt = DateTime.UtcNow,
            Depots = [DepotType.PUBLIC_PLACE],
            Timeslots = [TimeslotType.WEEKEND]
        },
        new Listing
        {
            Id = 3,
            Title = "Proche",
            Details = "Disponible pour aider à porter des meubles",
            Owner = _ownerNear,
            OwnerId = _ownerNear.Id,
            Category = _category2,
            CategoryId = _category2.Id,
            Type = ListingType.CLASSIC,
            CreatedAt = DateTime.UtcNow,
            Depots = [DepotType.HOME, DepotType.PUBLIC_PLACE],
            Timeslots = [TimeslotType.MORNING, TimeslotType.AFTERNOON]
        }
    ];

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock         = new Mock<IRepositoryFactory>();
        _listingRepositoryMock         = new Mock<IListingRepository>();
        _distanceCalculatorServiceMock = new Mock<IDistanceCalculatorService>();

        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);

        _distanceCalculatorServiceMock.Setup(s => s.CalculateDistance(_connectedUser.Latitude!.Value, _connectedUser.Longitude!.Value, _ownerFar.Latitude  ?? 0, _ownerFar.Longitude  ?? 0)).Returns(120.0);
        _distanceCalculatorServiceMock.Setup(s => s.CalculateDistance(_connectedUser.Latitude!.Value, _connectedUser.Longitude!.Value, _ownerNear.Latitude ?? 0, _ownerNear.Longitude ?? 0)).Returns(5.0);
        _distanceCalculatorServiceMock.Setup(s => s.CalculateDistance(_connectedUser.Latitude!.Value, _connectedUser.Longitude!.Value, _ownerMid.Latitude  ?? 0, _ownerMid.Longitude  ?? 0)).Returns(60.0);
    }

    private SearchListingsUseCase CreateUseCase() =>
        new(_repositoryFactoryMock.Object, _distanceCalculatorServiceMock.Object);

    [Test]
    public async Task ExecuteAsync_FilterWithQuery_ReturnsMatchingListings()
    {
        var allListings = CreateAllListings();
        var filter      = new ListingFilterDto { Query = "loin" };
        _listingRepositoryMock.Setup(r => r.SearchListingsAsync(filter))
            .ReturnsAsync(allListings.Where(l => l.Id == 1).ToList());

        var result = await CreateUseCase().ExecuteAsync(filter);

        Assert.That(result.Items, Has.Count.EqualTo(1));
        Assert.That(result.Items[0].Listing.Title, Is.EqualTo("Loin"));
    }

    [Test]
    public async Task ExecuteAsync_FilterWithCategoryId_ReturnsMatchingListings()
    {
        var allListings = CreateAllListings();
        var filter      = new ListingFilterDto { CategoryId = 2 };
        _listingRepositoryMock.Setup(r => r.SearchListingsAsync(filter))
            .ReturnsAsync(allListings.Where(l => l.CategoryId == 2).ToList());

        var result = await CreateUseCase().ExecuteAsync(filter);

        Assert.That(result.Items, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ExecuteAsync_QueryMatchesNoListing_ReturnsEmptyList()
    {
        var filter = new ListingFilterDto { Query = "inexistant" };
        _listingRepositoryMock.Setup(r => r.SearchListingsAsync(filter)).ReturnsAsync([]);

        var result = await CreateUseCase().ExecuteAsync(filter);

        Assert.That(result.Items, Is.Empty);
    }

    [Test]
    public void ExecuteAsync_NullFilter_ThrowsInvalidListingFilterException()
    {
        Assert.ThrowsAsync<InvalidListingFilterException>(() =>
            CreateUseCase().ExecuteAsync(null!));
    }

    [Test]
    public void ExecuteAsync_EmptyQuery_ThrowsInvalidListingFilterException()
    {
        Assert.ThrowsAsync<InvalidListingFilterException>(() =>
            CreateUseCase().ExecuteAsync(new ListingFilterDto { Query = "" }));
    }

    [Test]
    public void ExecuteAsync_WhitespaceQuery_ThrowsInvalidListingFilterException()
    {
        Assert.ThrowsAsync<InvalidListingFilterException>(() =>
            CreateUseCase().ExecuteAsync(new ListingFilterDto { Query = "   " }));
    }

    [Test]
    public void ExecuteAsync_QueryTooLong_ThrowsInvalidListingFilterException()
    {
        Assert.ThrowsAsync<InvalidListingFilterException>(() =>
            CreateUseCase().ExecuteAsync(new ListingFilterDto { Query = new string('a', 101) }));
    }

    [Test]
    public void ExecuteAsync_InvalidCategoryId_ThrowsInvalidListingFilterException()
    {
        Assert.ThrowsAsync<InvalidListingFilterException>(() =>
            CreateUseCase().ExecuteAsync(new ListingFilterDto { CategoryId = -1 }));
    }

    [Test]
    public void ExecuteAsync_NegativeMaxDistance_ThrowsInvalidListingFilterException()
    {
        Assert.ThrowsAsync<InvalidListingFilterException>(() =>
            CreateUseCase().ExecuteAsync(new ListingFilterDto { MaxDistanceKm = -5 }));
    }

    [Test]
    public async Task ExecuteAsync_WithDistance_SortsAndFiltersCorrectly()
    {
        var listings = CreateDistanceListings();

        // Filtre à 200 km → tous les 3 passent, triés par distance croissante
        var filterAll = new ListingFilterDto { MaxDistanceKm = 200 };
        _listingRepositoryMock.Setup(r => r.SearchListingsAsync(filterAll)).ReturnsAsync(listings);

        var resultAll = await CreateUseCase().ExecuteAsync(filterAll, _connectedUser.Latitude, _connectedUser.Longitude);

        Assert.That(resultAll.Items, Has.Count.EqualTo(3));
        Assert.That(resultAll.Items[0].DistanceKm, Is.EqualTo(5.0));
        Assert.That(resultAll.Items[1].DistanceKm, Is.EqualTo(60.0));
        Assert.That(resultAll.Items[2].DistanceKm, Is.EqualTo(120.0));

        // Filtre à 50 km → seul "Proche" (5 km) passe, "Milieu" (60) et "Loin" (120) exclus
        var filterStrict = new ListingFilterDto { MaxDistanceKm = 50 };
        _listingRepositoryMock.Setup(r => r.SearchListingsAsync(filterStrict)).ReturnsAsync(listings);

        var resultStrict = await CreateUseCase().ExecuteAsync(filterStrict, _connectedUser.Latitude, _connectedUser.Longitude);

        Assert.That(resultStrict.Items, Has.Count.EqualTo(1));
        Assert.That(resultStrict.Items[0].Listing.Title, Is.EqualTo("Proche"));
    }

    [Test]
    public async Task ExecuteAsync_WithoutUser_DistanceKmIsNullAndServiceNeverCalled()
    {
        var allListings = CreateAllListings();
        var filter      = new ListingFilterDto { Query = "perceuse" };
        _listingRepositoryMock.Setup(r => r.SearchListingsAsync(filter))
            .ReturnsAsync(allListings.Where(l => l.Id == 1).ToList());

        var result = await CreateUseCase().ExecuteAsync(filter);

        Assert.That(result.Items.All(t => t.DistanceKm == null), Is.True);
        _distanceCalculatorServiceMock.Verify(
            s => s.CalculateDistance(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<double>(), It.IsAny<double>()),
            Times.Never);
    }

    [Test]
    public async Task ExecuteAsync_OwnerWithoutCoords_AppearsLastAndDistanceIsNull()
    {
        var ownerNoCoords = new User { Id = 21, Username = "nc", Email = "nc@test.com", FirstName = "B", LastName = "B", Status = UserStatus.PENDING };
        var listings = new List<Listing>
        {
            new() { Id = 20, Title = "Sans coords", Details = "d", Owner = ownerNoCoords, OwnerId = 21,           Category = _category1, CategoryId = 1, Type = ListingType.CLASSIC, CreatedAt = DateTime.UtcNow, Depots = [DepotType.HOME], Timeslots = [TimeslotType.WEEKEND] },
            new() { Id = 21, Title = "Avec coords", Details = "d", Owner = _ownerNear,   OwnerId = _ownerNear.Id, Category = _category1, CategoryId = 1, Type = ListingType.CLASSIC, CreatedAt = DateTime.UtcNow, Depots = [DepotType.HOME], Timeslots = [TimeslotType.WEEKEND] },
        };

        var filter = new ListingFilterDto();
        _listingRepositoryMock.Setup(r => r.SearchListingsAsync(filter)).ReturnsAsync(listings);
        // Owner sans coords → DistanceKm null (on ne calcule pas si l'owner n'a pas de coordonnées)

        var result = await CreateUseCase().ExecuteAsync(filter, _connectedUser.Latitude, _connectedUser.Longitude);

        Assert.That(result.Items, Has.Count.EqualTo(2));
        Assert.That(result.Items[0].Listing.Title, Is.EqualTo("Avec coords"));
        Assert.That(result.Items[0].DistanceKm,    Is.EqualTo(5.0));
        Assert.That(result.Items[1].Listing.Title, Is.EqualTo("Sans coords"));
        Assert.That(result.Items[1].DistanceKm,    Is.Null);
    }
}
