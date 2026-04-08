using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.AdminUseCases;

public class GetDashboardStatsUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<DashboardStatsDto> ExecuteAsync(long adminUserId)
    {
        await CheckBusinessRulesAsync(adminUserId);

        var userRepository = repositoryFactory.UserRepository();
        var listingRepository = repositoryFactory.ListingRepository();
        var categoryRepository = repositoryFactory.CategoryRepository();

        var now = DateTime.UtcNow;
        var oneWeekAgo = now.AddDays(-7);
        var startOfCurrentMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var startOfLastMonth = startOfCurrentMonth.AddMonths(-1);

        var totalUsers = await userRepository.CountAsync();
        var totalActiveUsers = await userRepository.CountAsync(u => u.Status == UserStatus.ACTIVE);
        var totalPendingUsers = await userRepository.CountAsync(u => u.Status == UserStatus.PENDING);

        var totalListings = await listingRepository.CountAsync();
        var weeklyListings = await listingRepository.CountAsync(l => l.CreatedAt >= oneWeekAgo);

        var currentMonthNewUsers = await userRepository.CountAsync(u => u.CreatedAt >= startOfCurrentMonth);
        var lastMonthNewUsers = await userRepository.CountAsync(u => u.CreatedAt >= startOfLastMonth && u.CreatedAt < startOfCurrentMonth);

        double percentageChange = 0;
        if (lastMonthNewUsers > 0)
        {
            percentageChange = Math.Round((currentMonthNewUsers - lastMonthNewUsers) / (double)lastMonthNewUsers * 100, 2);
        }
        else if (currentMonthNewUsers > 0)
        {
            percentageChange = 100;
        }

        var categories = await categoryRepository.FindAllAsync();
        var totalCategories = await categoryRepository.CountAsync();

        var listingsByCategory = new Dictionary<string, int>();
        foreach (var category in categories)
        {
            var count = await listingRepository.CountAsync(l => l.CategoryId == category.Id);
            listingsByCategory[category.Label] = count;
        }

        return new DashboardStatsDto
        {
            TotalUsers = totalUsers,
            TotalActiveUsers = totalActiveUsers,
            TotalPendingUsers = totalPendingUsers,
            TotalListings = totalListings,
            TotalWeeklyListings = weeklyListings,
            TotalCategories = totalCategories,
            TotalListingsByCategory = listingsByCategory,
            TotalMonthlyNewUsers = currentMonthNewUsers,
            MonthlyNewUsersPercentageChange = percentageChange
        };
    }

    private async Task CheckBusinessRulesAsync(long adminUserId)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(adminUserId);
        if (user == null)
            throw new UserNotFoundException();
    }
}
