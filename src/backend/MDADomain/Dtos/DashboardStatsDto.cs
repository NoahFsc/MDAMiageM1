namespace MDADomain.Dtos;

public class DashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int TotalActiveUsers { get; set; }
    public int TotalPendingUsers { get; set; }

    public int TotalListings { get; set; }
    public int TotalWeeklyListings { get; set; }

    public int TotalCategories { get; set; }
    public Dictionary<string, int> TotalListingsByCategory { get; set; } = new();

    public int TotalMonthlyNewUsers { get; set; }
    public double MonthlyNewUsersPercentageChange { get; set; }
}
