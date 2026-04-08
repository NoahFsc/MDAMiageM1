using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.UseCases.AdminUseCases;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MDAUnitTest.UseCases.AdminUseCases;

[TestFixture]
public class GetDashboardStatsUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IListingRepository> _listingRepositoryMock;
    private Mock<ICategoryRepository> _categoryRepositoryMock;

    [SetUp]
    public void SetUp()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _listingRepositoryMock = new Mock<IListingRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();

        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ListingRepository()).Returns(_listingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.CategoryRepository()).Returns(_categoryRepositoryMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ValidAdmin_ReturnsDashboardStats()
    {
        var adminId = 1L;
        var now = DateTime.UtcNow;
        var startOfCurrentMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var startOfLastMonth = startOfCurrentMonth.AddMonths(-1);

        var adminUser = new User
        {
            Id = adminId,
            Username = "admin",
            Email = "admin@example.com",
            FirstName = "Admin",
            LastName = "User",
            Status = UserStatus.ACTIVE,
            CreatedAt = startOfCurrentMonth.AddMonths(-2)
        };

        var pendingUser = new User
        {
            Id = 2,
            Username = "pending",
            Email = "pending@example.com",
            FirstName = "Pending",
            LastName = "User",
            Status = UserStatus.PENDING,
            CreatedAt = startOfCurrentMonth.AddDays(1)
        };

        var lastMonthUser = new User
        {
            Id = 3,
            Username = "lastMonth",
            Email = "lm@example.com",
            FirstName = "LM",
            LastName = "User",
            Status = UserStatus.ACTIVE,
            CreatedAt = startOfLastMonth.AddDays(5)
        };

        _userRepositoryMock.Setup(r => r.FindAsync(adminId)).ReturnsAsync(adminUser);

        var category = new Category { Id = 1, Label = "Outils" };
        var category2 = new Category { Id = 2, Label = "Jardin" };
        _categoryRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync(new List<Category> { category, category2 });

        var listing1 = new Listing
        {
            Id = 1,
            Title = "L1",
            Details = "D1",
            Category = category,
            CategoryId = category.Id,
            Owner = adminUser,
            OwnerId = adminUser.Id,
            CreatedAt = now.AddDays(-2),
            Status = ListingStatus.ACTIVE,
            Type = ListingType.CLASSIC,
            Depots = new List<DepotType>(),
            Timeslots = new List<TimeslotType>()
        };

        var listing2 = new Listing
        {
            Id = 2,
            Title = "L2",
            Details = "D2",
            Category = category,
            CategoryId = category.Id,
            Owner = adminUser,
            OwnerId = adminUser.Id,
            CreatedAt = now.AddDays(-2),
            Status = ListingStatus.ACTIVE,
            Type = ListingType.CLASSIC,
            Depots = new List<DepotType>(),
            Timeslots = new List<TimeslotType>()
        };

        _listingRepositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync(new List<Listing> { listing1, listing2 });

        // Le matching des expressions dans Moq peut être fragile, on simule CountAsync dynamiquement
        _listingRepositoryMock.Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Listing, bool>>?>()))
            .ReturnsAsync((System.Linq.Expressions.Expression<Func<Listing, bool>>? predicate) =>
            {
                var list = new List<Listing> { listing1, listing2 };
                if (predicate == null) return list.Count;
                var compiled = predicate.Compile();
                return list.Count(compiled);
            });

        _userRepositoryMock.Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>?>()))
            .ReturnsAsync((System.Linq.Expressions.Expression<Func<User, bool>>? predicate) =>
            {
                var list = new List<User> { adminUser, pendingUser, lastMonthUser };
                if (predicate == null) return list.Count;
                var compiled = predicate.Compile();
                return list.Count(compiled);
            });

        _categoryRepositoryMock.Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Category, bool>>?>()))
            .ReturnsAsync((System.Linq.Expressions.Expression<Func<Category, bool>>? predicate) => 
            {
                var list = new List<Category> { category, category2 };
                if (predicate == null) return list.Count;
                var compiled = predicate.Compile();
                return list.Count(compiled);
            });

        var useCase = new GetDashboardStatsUseCase(_repositoryFactoryMock.Object);
        var stats = await useCase.ExecuteAsync(adminId);

        Assert.That(stats, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(stats.TotalUsers, Is.EqualTo(3));
            Assert.That(stats.TotalActiveUsers, Is.EqualTo(2));
            Assert.That(stats.TotalPendingUsers, Is.EqualTo(1));
            Assert.That(stats.TotalListings, Is.EqualTo(2));
            Assert.That(stats.TotalWeeklyListings, Is.EqualTo(2));
            Assert.That(stats.TotalCategories, Is.EqualTo(2));
            Assert.That(stats.TotalListingsByCategory.ContainsKey("Outils"), Is.True);
            Assert.That(stats.TotalListingsByCategory["Outils"], Is.EqualTo(2));
            Assert.That(stats.TotalMonthlyNewUsers, Is.EqualTo(1));
            Assert.That(stats.MonthlyNewUsersPercentageChange, Is.EqualTo(0));
        });
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>())).ReturnsAsync((User?)null);
        var useCase = new GetDashboardStatsUseCase(_repositoryFactoryMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => useCase.ExecuteAsync(99));
    }
}
